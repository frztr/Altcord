using ApplicationLayer.Voice.Connect;
using ApplicationLayer.Voice.Disconnect;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Authorize]
[Route("voice")]
public class VoiceController(IMediator mediator) : ControllerBase
{
    [HttpPost("connect")]
    public async Task<IActionResult> Connect([FromBody] ConnectVoiceCommand body, CancellationToken ct)
    {
        Result<ConnectVoiceResponse> r = await mediator.Send(body, ct);
        if (r.IsSuccess) return Ok(r.Value);
        return BadRequest(new { error = r.Error });
    }
    
    [HttpPost("disconnect")]
    public async Task<IActionResult> Disconnect([FromBody] DisconnectVoiceCommand body, CancellationToken ct)
    {
        Result r = await mediator.Send(body, ct);
        if (r.IsSuccess) return Ok();
        return BadRequest(new { error = r.Error });
    }
}