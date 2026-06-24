using ChatBoti8aAPI.Configuration;
using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

public class WhatsAppService : IWhatsAppService
{
    private readonly TwilioSettings _twilio;
    private readonly IGoogleCloudStorageService _googleCloudStorageService;

    public WhatsAppService(IOptions<TwilioSettings> twilioOptions, IGoogleCloudStorageService googleCloudStorageService)
    {
        _twilio = twilioOptions.Value;
        _googleCloudStorageService = googleCloudStorageService;
    }
    public async Task SendPdfAsync(string wspUsePhoneNumber, byte[] pdfBytes)
    {
        TwilioClient.Init(_twilio.AccountSid, _twilio.AuthToken);

        string fromNumber = "whatsapp:" + _twilio.FromNumber;
        string toNumber = "whatsapp:" + "+" + wspUsePhoneNumber;

        string fileName = $"temp/{Guid.NewGuid()}.pdf";

        await _googleCloudStorageService.UploadPdfAsync(pdfBytes, fileName);

        string signedUrl = _googleCloudStorageService.GenerateSignedUrl(fileName, 10);

        var msg = await MessageResource.CreateAsync(
            from: fromNumber,
            to: toNumber,
            mediaUrl: new List<Uri> { new Uri(signedUrl) }
        );
        await _googleCloudStorageService.DeleteFileAsync(fileName);
    }
    public async Task<bool> SendTextAsync(string wspUserPhoneNumber, string message)
    {
        try
        {
            TwilioClient.Init(_twilio.AccountSid, _twilio.AuthToken);

            if (string.IsNullOrWhiteSpace(wspUserPhoneNumber))
                throw new ArgumentException("El numero de telefono no puede estar vacio");

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("El mensaje no puede estar vacio");

            string fromNumber = "whatsapp:" + _twilio.FromNumber;
            string toNumber = "whatsapp:+" + wspUserPhoneNumber;

            var msg = await MessageResource.CreateAsync(
                body: message,
                from: fromNumber,
                to: toNumber
            );

            return msg != null && !string.IsNullOrEmpty(msg.Sid);
        }
        catch (TaskCanceledException)
        {
            return false;
        }
        catch (Twilio.Exceptions.ApiException)
        {
            return false;
        }
        catch (Exception)
        {
            return false;
        }
    }

}
