using ApplicationLayer.Server.Create;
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
}