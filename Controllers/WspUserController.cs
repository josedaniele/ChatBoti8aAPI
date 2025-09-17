using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotAcaciaAPI.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class WspUserController: ControllerBase
    {
        private readonly IWspUserService _wspUserService;

        public WspUserController(IWspUserService wspUserService)
        {
            _wspUserService = wspUserService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] WspUserDto userDto)
        {
            WspUser user = await _wspUserService.CreateUser(userDto);
            return CreatedAtRoute(nameof(GetUser), new { phoneNumber = userDto.PhoneNumber }, userDto);
        }

        [HttpGet("{phoneNumber}", Name = nameof(GetUser))]
        public async Task<IActionResult> GetUser(string phoneNumber)
        {
            WspUser? user = await _wspUserService.GetUserByPhoneNumber(phoneNumber);
            if (user == null) return NotFound("Usuario no encontrado");
            return Ok(user);
        }

    }
}
