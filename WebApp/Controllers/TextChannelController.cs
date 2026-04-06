using ApplicationLayer.TextChannels.Create;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Authorize]
[Route("textChannels")]
public sealed class TextChannelController(IMediator mediator) : ControllerBase
{
    public sealed record CreateTextChannelRequest(Guid ServerId, string Name, bool IsPrivate = false);
    [HttpPost("create")]
    public async Task<IActionResult> CreateTextChannel([FromBody] CreateTextChannelRequest body, CancellationToken ct)
    {
        Result<CreatedTextChannelDto> result = await mediator.Send(
            new CreateTextChannelCommand(body.ServerId, body.Name, body.IsPrivate),
            ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }
}