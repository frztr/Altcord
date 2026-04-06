using ApplicationLayer.Server.Create;
using ApplicationLayer.Server.Delete;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Authorize]
[Route("servers")]
public sealed class ServersController(IMediator mediator) : ControllerBase
{
    public sealed record CreateServerRequest(string Name);

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateServerRequest body, CancellationToken ct)
    {
        Result<CreatedServerDto> result = await mediator.Send(new CreateServerCommand(body.Name), ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }

    public sealed record DeleteServerRequest(Guid ServerId);

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteServerRequest body, CancellationToken ct)
    {
        Result result = await mediator.Send(new DeleteServerCommand(body.ServerId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }
}