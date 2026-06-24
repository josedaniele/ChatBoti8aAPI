using ChatBoti8aAPI.Data.Models.WspUser;
using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatBoti8aAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WspUserController: ControllerBase
    {
        private readonly IWspUserService _wspUserService;
        private readonly IAdminService _adminService;
        private readonly IQdrantService _qdrantService;

        public WspUserController(IWspUserService wspUserService, IAdminService adminService, IQdrantService qdrantService)
        {
            _wspUserService = wspUserService;
            _adminService = adminService;
            _qdrantService = qdrantService;
        }

        [HttpGet("{phoneNumber}", Name = nameof(GetUserByPhoneNumber))]
        public async Task<IActionResult> GetUserByPhoneNumber(string phoneNumber)
        {
            WspUserPublicDto? user = await _wspUserService.GetUserByPhoneNumber(phoneNumber);
            if (user == null) return NotFound("Usuario no encontrado");
            return Ok(user);
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            List<WspUserPublicDto> users = await _wspUserService.GetAllUsers();
            return Ok(users);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("by-enterprise")]
        public async Task<IActionResult> GetAllUsersByEnterprise()
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null) return Unauthorized("No se pudo obtener el email del administrador.");
            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);
            List<WspUserPublicDto> users = await _wspUserService.GetAllUsersByEnterprise(enterpriseId);
            return Ok(users);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] WspUserDto userDto)
        {
            if (userDto == null)
            {
                return BadRequest("La solicitud no puede ser nula");
            }

            WspUserPublicDto? userInUse = await _wspUserService.GetUserByPhoneNumber(userDto.PhoneNumber);
            if (userInUse != null)
            {
                return Conflict("Este numero ya esta en uso");
            }
            
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);

            WspUserPublicDto user = await _wspUserService.CreateUser(userDto,enterpriseId);
            return CreatedAtRoute(nameof(GetUserByPhoneNumber), new { phoneNumber = user.PhoneNumber }, user);
        }
        [Authorize (Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> EditUser([FromBody] WspUserDto userDto)
        {
            if (userDto == null)
            {
                return BadRequest("La solicitud no puede ser nula");
            }

            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);
            WspUserPublicDto? wspUserToUpdate = await _wspUserService.GetUserByPhoneNumber(userDto.PhoneNumber);
                
            if (wspUserToUpdate == null) return NotFound("Usuario no encontrado");
            if (wspUserToUpdate.EnterpriseId != enterpriseId) return Unauthorized();   
     
            WspUserPublicDto updatedUser = await _wspUserService.EditWspUser(userDto);
            return Ok(updatedUser);
        }
        [Authorize (Roles = "Admin")]
        [HttpDelete]
        public async Task<IActionResult> DeleteUser([FromBody] string phoneNumber)
        {
            try
            {
                var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                string? email = emailClaim?.Value;
                if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

                Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);
                var collectionName = $"enterprise_{enterpriseId}";

                WspUserPublicDto wspUserToDelete = await _wspUserService.GetUserByPhoneNumber(phoneNumber);
                
                if (wspUserToDelete == null) return NotFound("Usuario no encontrado");

                if (wspUserToDelete.EnterpriseId != enterpriseId) return Unauthorized();   
     
                await _qdrantService.DeleteByPhoneNumberAsync(collectionName, phoneNumber);
                await _wspUserService.DeleteWspUser(phoneNumber);
                return NoContent();
            }
            catch( KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
