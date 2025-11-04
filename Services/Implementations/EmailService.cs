using ChatBoti8aAPI.Helpers;
using ChatBoti8aAPI.Services.Interfaces;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace ChatBoti8aAPI.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly string _sendGridApiKey;

        public EmailService(IConfiguration configuration)
        {
            _sendGridApiKey = SecretHelper.GetSecret(
                "SENDGRID_API_KEY",
                "/run/secrets/sendgrid_api_key"
            ) ?? throw new InvalidOperationException("SendGrid API Key no configurada");
        }

        public async Task<int> SendEmailAsync(string toEmail, string subject, string htmlContent)
        {
            SendGridClient client = new SendGridClient(_sendGridApiKey);
            EmailAddress from = new EmailAddress("i8aone@gmail.com", "i8a");
            EmailAddress to = new EmailAddress(toEmail);
            var msg = MailHelper.CreateSingleEmail(from, to, subject, null, htmlContent);

            Response response = await client.SendEmailAsync(msg);
            if (response.StatusCode != System.Net.HttpStatusCode.Accepted)
            {
                return (int)response.StatusCode;
            }

            return 200;
        }
    }
}
