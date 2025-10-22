using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class GoogleDriveController : ControllerBase
{
    private readonly IGoogleDriveService _googleDriveService;

    public GoogleDriveController( IGoogleDriveService googleDriveService)
    {
        _googleDriveService = googleDriveService;
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("auth-url/{enterpriseId:guid}")]
    public IActionResult GetAuthorizationUrl(Guid enterpriseId)
    {
        try
        {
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

            return Redirect($"https://admin.i8a.com.ar")");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Error procesando el callback");
        }
    }
}
