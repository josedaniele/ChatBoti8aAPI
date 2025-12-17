using ChatBoti8aAPI.Data.Models;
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
        public async Task<int> SendContactEmailAsync(ContactForm request)
        {
            string subject = "Nuevo mensaje desde la web";

            string html = $@"
                <h3>Nuevo contacto desde el formulario de la landing</h3>
                <p><strong>Nombre:</strong> {request.Name}</p>
                <p><strong>Localidad:</strong> {request.Town}</p>
                <p><strong>Provincia:</strong> {request.State}</p>
                <p><strong>Email:</strong> {request.Email}</p>
                <p><strong>Mensaje:</strong><br>{request.Message}</p>
            ";

            return await SendEmailAsync("i8aone@gmail.com", subject, html);
        }
    }
}
