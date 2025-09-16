using Microsoft.AspNetCore.Mvc;
using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.Services.Interfaces;

namespace ChatBotAcaciaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperAdminController : ControllerBase
    {
        private readonly ISuperAdminService _superAdminService;
        private readonly IUserService _userService;

        public SuperAdminController(ISuperAdminService superAdminService, IUserService userService)
        {
            _superAdminService = superAdminService;
            _userService = userService;
        }

        [HttpGet("{email}", Name = nameof(GetSuperAdminByEmail))]
        public IActionResult GetSuperAdminByEmail(string email)
        {
            try
            {
                UserPublicDto user = _superAdminService.GetSuperAdminByEmail(email);
                if (user == null)
                {
                    return NotFound();
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener el administrador por correo electrónico: " + ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetAllAdmins()
        {
            try
            {
                List<UserPublicDto> superAdmins = _superAdminService.GetAllSuperAdmins();
                return Ok(superAdmins);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener la lista de administradores: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateSuperAdmin([FromBody] UserDto userDto)
        {
                if (userDto == null)
                {
                    return BadRequest("La solicitud no puede ser nula");
                }
                UserPublicDto? userInUse = await _userService.GetUserByEmail(userDto.Email);
                if(userInUse != null)
                {
                return Conflict("Este email ya esta en uso");
                }
                UserPublicDto createdAdmin = _superAdminService.CreateSuperAdmin(userDto);
                await _superAdminService.SaveChangesAsync();
            return CreatedAtRoute(nameof(GetSuperAdminByEmail), new { email = userDto.Email }, userDto);
        }
        [HttpPut]
        public async Task<IActionResult> EditSuperAdmin(EditUserDto superAdminEdited, string emailSuperAdmin)
        {
            if (superAdminEdited == null || emailSuperAdmin == null)
            {
                return BadRequest();
            }
                UserPublicDto superAdminEdit= _superAdminService.EditSuperAdmin(superAdminEdited, emailSuperAdmin);
                if(superAdminEdit == null)
                {
                    return NotFound($"El admin con correo electrónico '{emailSuperAdmin}' no se encontró.");
            }
                await _superAdminService.SaveChangesAsync();
                return Ok(superAdminEdited);
        }
        [HttpDelete("{superAdminEmail}")]
        public async Task<IActionResult> DeleteUser(string superAdminEmail)
        {
                UserPublicDto superAdminToDelete = _superAdminService.GetSuperAdminByEmail(superAdminEmail);
                if (superAdminToDelete == null)
                {
                    return NotFound("Admin inexistente");
                }
                _superAdminService.DeleteSuperAdmin((UserPublicDto) superAdminToDelete);
                await _superAdminService.SaveChangesAsync();
                return NoContent();
        }
    }
}
