using ChatBoti8aAPI.Data.Models;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IEmailService
    {
        Task<int> SendEmailAsync(string toEmail, string subject, string htmlContent);
        Task<int> SendContactEmailAsync(ContactForm request);
    }
}
