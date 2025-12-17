using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ChatBoti8aAPI.Controllers
{
    [EnableRateLimiting("ContactLimit")]
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : ControllerBase
    {
        private readonly IEmailService _emailservice;

        public ContactController(IEmailService emailService)
        {
            _emailservice = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> SendContactMessage([FromBody] ContactForm request)
        {
            int status = await _emailservice.SendContactEmailAsync(request);

            if (status == 200)
                return Ok(new { message = "Mensaje enviado correctamente." });

            return StatusCode(status, new { error = "No se pudo enviar el mensaje." });
        }
    }
}
