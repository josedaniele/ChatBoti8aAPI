using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Twilio.TwiML;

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
    public async Task<IActionResult> ReceiveMessage([FromBody] MessageRequestDto request)
    {
        var response = await _queryService.AnswerUserQueryAsync("local",request.Message);
        return Ok(new { reply = response });
    }
    [HttpPost("twilio")]
    public async Task<IActionResult> ReceiveFromWhatsApp([FromForm] string AccountSid, [FromForm] string Body)
    {
        Console.WriteLine($"Mensaje desde WhatsApp {AccountSid}: {Body}");

        var response = await _queryService.AnswerUserQueryAsync(AccountSid, Body);

        var twiml = new MessagingResponse();
        twiml.Message(response);

        return Content(twiml.ToString(), "application/xml");
    }
}
