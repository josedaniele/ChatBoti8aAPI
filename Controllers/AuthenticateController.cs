using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.Data.Models.User;
using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ChatBoti8aAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _config;

        public AuthenticateController(IUserService userService, IConfiguration config)
        {
            _userService = userService;
            _config = config;
        }
        [HttpPost]
        [EnableRateLimiting("LoginLimit")]
        public async Task<IActionResult> Authenticate([FromBody] CredentialsDto credentialDto)
        {
            BaseResponse validateResult = await _userService.ValidateUser(credentialDto.Email, credentialDto.Password);
            if (!validateResult.Result)
            {
                return BadRequest(validateResult.Message);
            }
            UserPublicDto? user = await _userService.GetUserByEmail(credentialDto.Email);
            if (user == null)
            {
                return BadRequest("Usuario no encontrado");
            }
            // Configura la clave de seguridad
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Authentication:SecretForKey"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Claims
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim("role", user.UserType),
                new Claim("name", user.Name),
                new Claim("lastName", user.LastName)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Authentication:Issuer"],
                audience: _config["Authentication:Audience"],
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            string tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(tokenString);
        }
    }
}
