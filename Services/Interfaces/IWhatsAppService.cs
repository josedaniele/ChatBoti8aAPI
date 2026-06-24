namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IWhatsAppService
    {
        Task SendPdfAsync(string wspUserId, byte[] pdfBytes);
        Task<bool> SendTextAsync(string wspUserPhoneNumber, string message);
    }
}
