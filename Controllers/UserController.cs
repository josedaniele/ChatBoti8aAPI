using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ChatBoti8aAPI.Data.Entities;
using System.ComponentModel.DataAnnotations;
using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.Data.Models.User;

namespace ChatBoti8aAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public IUserService _userService;
        public IEmailService _emailService;

        public UserController(IUserService userService, IEmailService emailService)
        {
            _userService = userService;
            _emailService = emailService;
        }

        [HttpPost("validateToken")]
        public async Task<IActionResult> ValidateToken([FromBody][Required(ErrorMessage = "Introduzca un token por favor")] string tokenRecover)
        {
            string tokenValidated = await _userService.ValidateToken(tokenRecover);
            if (tokenValidated == null) return BadRequest("Token invalido o inexistente");
            return Ok(tokenValidated);
        }

        [HttpPost("createToken")]
        public async Task<IActionResult> RecoverPassword([Required(ErrorMessage = "El email es obligatorio"), EmailAddress(ErrorMessage = "El email no tiene un formato válido")] string email)
        {
            try
            {
                UserPublicDto? UserToRecover = await _userService.GetUserByEmail(email);
                if (UserToRecover == null) return NotFound("El usuario con ese Email no existe");

                string tokenToSend = await _userService.GeneratePasswordResetToken(UserToRecover);
                string htmlContent = $@"
            <html>
            <body>
                <h1>Recuperación de Contraseña</h1>
                <p>Hemos recibido una solicitud para restablecer tu contraseña. Utiliza el siguiente token para proceder:</p>
                <p>Token: {tokenToSend}</p>
                <p>Si no has solicitado esta acción, puedes ignorar este mensaje.</p>
            </body>
            </html>";

                int response = await _emailService.SendEmailAsync(email, "Recuperacion de contraseña", htmlContent);
                if (response == 200) return Ok("Token enviado");
                return BadRequest($"Fallo la generacion del token{response}");
            }
            catch
            {
                return BadRequest();
            }
        }

        [HttpPatch]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto newPassword)
        {
            User userEdited = await _userService.ChangePassword(newPassword.tokenRecover, newPassword.newPassword);
            if (userEdited == null) return BadRequest("Token invalido");

            return Ok($"Su contraseña fue cambiada con exito");
        }
    }
}
