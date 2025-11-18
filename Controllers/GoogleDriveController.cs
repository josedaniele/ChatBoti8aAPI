using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
public class GoogleDriveController : ControllerBase
{
    private readonly IGoogleDriveService _googleDriveService;
    private readonly IAdminService _adminService;

    public GoogleDriveController( IGoogleDriveService googleDriveService, IAdminService adminService)
    {
        _googleDriveService = googleDriveService;
        _adminService = adminService;
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("auth-url")]
    public IActionResult GetAuthorizationUrl()
    {
        try
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);
            string authUrl = _googleDriveService.GetAuthorizationUrl(enterpriseId);
            return Ok(new { url = authUrl });
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Error generando la URL de autorización");
        }
    }
    [HttpGet("oauth2callback")]
    public async Task<IActionResult> OAuth2Callback([FromQuery] string code, [FromQuery] string state)
    {
        try
        {
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(state))
                return BadRequest("Faltan parámetros en la respuesta de Google");

            Guid enterpriseId = Guid.Parse(state);
            await _googleDriveService.ExchangeCodeAsync(code, enterpriseId);

            return Redirect($"https://admin.i8a.com.ar/files");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Error procesando el callback");
        }
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("is-authenticated")]
    public async Task<IActionResult> IsAuthenticated()
    {
        try
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);
            bool isAuthenticated = await _googleDriveService.IsAuthenticatedAsync(enterpriseId);

            return Ok(new { authenticated = isAuthenticated });
        }
        catch
        {
            return StatusCode(500, "Error al verificar autenticación de Google Drive");
        }
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("token")]
    public async Task<IActionResult> GetToken()
    {
        try
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);

            GoogleUserToken? token = await _googleDriveService.GetTokenIfValidAsync(enterpriseId);
            if (token == null) return Unauthorized("No autenticado con Google Drive");

            return Ok(new { accessToken = token.AccessToken });
        }
        catch
        {
            return StatusCode(500, "Error al obtener token de seguridad");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("select-folder")]
    public async Task<IActionResult> SelectFolder([FromBody] FolderSelectionDto dto)
    {
        try
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);
            await _googleDriveService.SetSelectedFolderAsync(enterpriseId, dto.FolderId, dto.FolderName);
            await _googleDriveService.SyncDriveFilesAsync(enterpriseId);
            return Ok("Carpeta seleccionada correctamente y sincronizacion ejecutada");
        }
        catch
        {
            return StatusCode(500, "Error seleccionando carpeta");
        }
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("selected-folder")]
    public async Task<IActionResult> GetSelectedFolder()
    {
        var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        string? email = emailClaim?.Value;
        if (email == null) return Unauthorized("No se pudo obtener el email del usuario.");

        Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);
        GoogleDriveFolder? folder = await _googleDriveService.GetSelectedFolderAsync(enterpriseId);
        if (folder == null) return NotFound();
        return Ok(folder);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("sync")]
    public async Task<IActionResult> SyncDriveFiles()
    {
        try
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null)
                return Unauthorized("No se pudo obtener el email del usuario.");

            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);

            await _googleDriveService.SyncDriveFilesAsync(enterpriseId);

            return Ok("Sincronización ejecutada correctamente");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Error sincronizando los archivos");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("disconnect")]
    public async Task<IActionResult> Disconnect()
    {
        try
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null)
                return Unauthorized("No se pudo obtener el email del usuario.");

            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);

            await _googleDriveService.DisconnectAsync(enterpriseId);

            return Ok("Conexión con Google Drive eliminada correctamente");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Error al desconectar la cuenta de Google Drive");
        }
    }

}
