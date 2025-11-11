using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Services.Interfaces;
using ChatBoti8aAPI.Services.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatBoti8aAPI.Data.Models
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileStorageService _fileStorageService;
        private readonly IAdminService _adminService;
        private readonly IFileRecordService _fileRecordService;

        public FileController(IFileStorageService fileStorageService, IAdminService adminService, IFileRecordService fileRecordService)
        {
            _fileStorageService = fileStorageService;
            _adminService = adminService;
            _fileRecordService = fileRecordService;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetFiles()
        {
            try
            {
                var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                string? email = emailClaim?.Value;
                if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");
                var enterpriseId = _adminService.GetEnterpriseByEmail(email);
                List<FileRecord> files = await _fileRecordService.GetFilesRecordAsync(enterpriseId);
                return Ok(files);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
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

                var layoutModes = Request.Form["UseLayoutModes"]
                    .Select(v => bool.TryParse(v, out var b) && b)
                    .ToList();

                List<FileUploadResult> results = await _fileStorageService.ProcessFilesAsync(model.Files, enterpriseId, layoutModes: layoutModes);
                return Ok(results);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
        [HttpDelete]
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

              return NoContent();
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

