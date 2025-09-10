
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotAcaciaAPI.Controllers
{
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
        public async Task<IActionResult> UploadFiles([FromForm] List<IFormFile> files)
        {
            if (files == null)
                return BadRequest("No files uploaded.");

            try
            {
                await _fileStorageService.ProcessFilesAsync(files);
                return Ok(new { Message = "Todos los archivos fueron procesados y embeddings guardados." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}

