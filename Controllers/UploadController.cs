using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatBotAcaciaAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IFileStorageService _fileStorageService;
        private readonly IAdminService _adminService;

        public UploadController(IFileStorageService fileStorageService, IAdminService adminService)
        {
            _fileStorageService = fileStorageService;
            _adminService = adminService;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost()]
        public async Task<IActionResult> UploadFiles([FromForm] FileUploadDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                string email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email).Value.ToString();
                var enterpriseId = _adminService.GetEnterpriseByEmail(email);
                await _fileStorageService.ProcessFilesAsync(model.Files, enterpriseId);
                return Ok(new { Message = "Todos los archivos fueron procesados y embeddings guardados." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

    }
}

