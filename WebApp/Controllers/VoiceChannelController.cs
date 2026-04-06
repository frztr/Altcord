using ApplicationLayer.VoiceChannels.Create;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Authorize]
[Route("voiceChannels")]
public class VoiceChannelController(IMediator mediator) : ControllerBase
{
    public sealed record CreateVoiceChannelRequest(Guid ServerId, string Name, bool IsPrivate = false);

    [HttpPost("create")]
    public async Task<IActionResult> CreateVoiceChannel([FromBody] CreateVoiceChannelRequest body, CancellationToken ct)
    {
        Result<CreatedVoiceChannelDto> result = await mediator.Send(
            new CreateVoiceChannelCommand(body.ServerId, body.Name, body.IsPrivate),
            ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }
}