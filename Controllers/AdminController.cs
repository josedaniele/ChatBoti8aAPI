using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotAcaciaAPI.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly IUserService _userService;
        private readonly IEnterpriseService _enterpriseService;

        public AdminController(IAdminService adminService, IUserService userService, IEnterpriseService enterpriseService)
        {
            _adminService = adminService;
            _userService = userService;
            _enterpriseService = enterpriseService;
        }

        [HttpGet("{email}", Name = nameof(GetAdminByEmail))]
        public IActionResult GetAdminByEmail(string email)
        {
            try
            {
                AdminPublicDto? user = _adminService.GetAdminByEmail(email);
                if (user == null)
                {
                    return NotFound("Admin no encontrado");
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
                List<AdminPublicDto> admins = _adminService.GetAllAdmins();
                return Ok(admins);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener la lista de administradores: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdmin([FromBody] AdminDto adminDto)
        {
            try
            {
                if (adminDto == null)
                {
                    return BadRequest("La solicitud no puede ser nula");
                }
                UserPublicDto? userInUse = await _userService.GetUserByEmail(adminDto.Email);
            
                if(userInUse != null)
                {
                    return Conflict("Este email ya esta en uso");
                }
            
                Guid existingEnterpriseId = await _enterpriseService.GetEnterpriseById(adminDto.EnterpriseId);
            
                AdminPublicDto createdAdmin = _adminService.CreateAdmin(adminDto);

                await _adminService.SaveChangesAsync();
            
                return CreatedAtRoute(nameof(GetAdminByEmail), new { email = createdAdmin.Email }, createdAdmin);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> EditAdmin(EditUserDto adminEdited, string emailAdmin)
        {
            if (adminEdited == null || emailAdmin == null)
            {
                return BadRequest();
            }
                UserPublicDto? adminEdit= _adminService.EditAdmin(adminEdited, emailAdmin);
                if(adminEdit == null)
                {
                    return NotFound($"El admin con correo electrónico '{emailAdmin}' no se encontró.");
            }
                await _adminService.SaveChangesAsync();
                return Ok(adminEdit);
        }
        [HttpDelete("{adminEmail}")]
        public async Task<IActionResult> DeleteAdmin(string adminEmail)
        {
                AdminPublicDto? adminToDelete = _adminService.GetAdminByEmail(adminEmail);
                if (adminToDelete == null)
                {
                    return NotFound("Admin inexistente");
                }
                _adminService.DeleteAdmin((AdminPublicDto) adminToDelete);
                await _adminService.SaveChangesAsync();
                return NoContent();
        }
    }
}
