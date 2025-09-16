using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.Services.Implementations;
using ChatBotAcaciaAPI.Services.Interfaces;
using DocumentFormat.OpenXml.Spreadsheet;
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
    private readonly IWspUserService _wspUserService;

    public WhatsAppController(IQueryService queryService, IConfiguration config, IWspUserService wspUserService)
    {
        _queryService = queryService;
        _config = config;
        _wspUserService = wspUserService;
    }
    
    [HttpPost("twilio")]
    public async Task<IActionResult> ReceiveFromWhatsApp([FromForm] string WaId, [FromForm] string Body)
    {
        var validator = new RequestValidator(_config["Twilio:AuthToken"]);
        var signature = Request.Headers["X-Twilio-Signature"];
        var url = Request.GetDisplayUrl();

        var form= Request.Form.ToDictionary(k => k.Key, v => v.Value.ToString());
        if (!validator.Validate(url, form, signature))
        {
            return Unauthorized();
        }
        WspUser? user = await _wspUserService.GetUserByPhoneNumber(WaId);
        if (user == null)
        {
            return NotFound();
        }
        var response = await _queryService.AnswerUserQueryAsync(WaId, user.EnterpriseId, Body);

        var twiml = new MessagingResponse();
        twiml.Message(response);

        return Content(twiml.ToString(), "application/xml");
    }
}
