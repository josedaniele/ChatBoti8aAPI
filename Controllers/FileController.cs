using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ChatBoti8aAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileStorageService _fileStorageService;
        private readonly IAdminService _adminService;

        public FileController(IFileStorageService fileStorageService, IAdminService adminService)
        {
            _fileStorageService = fileStorageService;
            _adminService = adminService;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost()]
        public async Task<IActionResult> UploadFiles([FromForm] FileUploadDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                string? email = emailClaim?.Value;

                if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

                var enterpriseId = _adminService.GetEnterpriseByEmail(email);
                await _fileStorageService.ProcessFilesAsync(model.Files, enterpriseId);
                return Ok(new { Message = "Todos los archivos fueron procesados y embeddings guardados." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
        [HttpDelete()]
        public async Task<IActionResult> DeleteFile([FromForm] string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return BadRequest("El nombre del archivo es requerido.");
            }
            try
            {
              var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
              string? email = emailClaim?.Value;
              if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

              Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);

              await _fileStorageService.DeleteFileAsync(enterpriseId, fileName);

              return Ok(new { Message = $"Archivo {fileName} y sus embeddings fueron eliminados." });
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

    }
}

