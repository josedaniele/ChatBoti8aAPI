using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Twilio.Security;
using Twilio.TwiML;

[Route("api/[controller]")]
[ApiController]
public class WhatsAppController : ControllerBase
{
    private readonly IQueryService _queryService;
    private readonly IConfiguration _config;

    public WhatsAppController(IQueryService queryService, IConfiguration config)
    {
        _queryService = queryService;
        _config = config;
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
        var validator = new RequestValidator(_config["Twilio:AuthToken"]);
        var signature = Request.Headers["X-Twilio-Signature"];
        var url = Request.GetDisplayUrl();

        var form= Request.Form.ToDictionary(k => k.Key, v => v.Value.ToString());
        if (!validator.Validate(url, form, signature))
        {
            return Unauthorized();
        }

        var response = await _queryService.AnswerUserQueryAsync(AccountSid, Body);

        var twiml = new MessagingResponse();
        twiml.Message(response);

        return Content(twiml.ToString(), "application/xml");
    }
}
