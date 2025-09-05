using ChatBotAcaciaAPI.Models;
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class WhatsAppController : ControllerBase
{
    private readonly IQueryService _queryService;

    public WhatsAppController(IQueryService queryService)
    {
        _queryService = queryService;
    }

    [HttpPost]
    public async Task<IActionResult> ReceiveMessage([FromBody] MessageRequest request)
    {
        var response = await _queryService.AnswerUserQueryAsync(request.Message);
        return Ok(new { reply = response });
    }
}
