using ChatBotAcaciaAPI.Models;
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
    public async Task<IActionResult> ReceiveMessage([FromBody] MessageRequest request)
    {
        var response = await _queryService.AnswerUserQueryAsync(request.Message);
        return Ok(new { reply = response });
    }
    [HttpPost("twilio")]
    public async Task<IActionResult> ReceiveFromWhatsApp([FromForm] string From, [FromForm] string Body)
    {
        Console.WriteLine($"Mensaje desde WhatsApp {From}: {Body}");

        var response = await _queryService.AnswerUserQueryAsync(Body);

        var twiml = new MessagingResponse();
        twiml.Message(response);

        return Content(twiml.ToString(), "application/xml");
    }
}
