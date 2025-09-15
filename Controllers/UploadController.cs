using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotAcaciaAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IFileStorageService _fileStorageService;

        public UploadController(IFileStorageService fileStorageService)
        {
            _fileStorageService = fileStorageService;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost()]
        public async Task<IActionResult> UploadFiles([FromForm] FileUploadDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _fileStorageService.ProcessFilesAsync(model.Files);
                return Ok(new { Message = "Todos los archivos fueron procesados y embeddings guardados." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

    }
}

