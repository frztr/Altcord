using ApplicationLayer.InviteLinks.Create;
using ApplicationLayer.Server.Create;
using ApplicationLayer.Server.Delete;
using ApplicationLayer.Server.Get;
using ApplicationLayer.Server.JoinByLink;
using ApplicationLayer.Server.Leave;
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

    [HttpGet("get/{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        Result<ServerDetailsDto> result = await mediator.Send(new GetServerQuery(id), ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }

    public sealed record CreateInviteLinkRequest(Guid ServerId, DateTime? Expired);

    [HttpPost("createInviteLink")]
    public async Task<IActionResult> CreateInviteLink([FromBody] CreateInviteLinkRequest body, CancellationToken ct)
    {
        Result<CreatedInviteLinkDto> result = await mediator.Send(
            new CreateInviteLinkCommand(body.ServerId, body.Expired),
            ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }

    public sealed record JoinByLinkRequest(Guid InviteLinkId);

    [HttpPost("joinByLink")]
    public async Task<IActionResult> JoinByLink([FromBody] JoinByLinkRequest body, CancellationToken ct)
    {
        Result result = await mediator.Send(new JoinServerByLinkCommand(body.InviteLinkId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }

    public sealed record LeaveServerRequest(Guid ServerId);

    [HttpPost("leave")]
    public async Task<IActionResult> Leave([FromBody] LeaveServerRequest body, CancellationToken ct)
    {
        Result result = await mediator.Send(new LeaveServerCommand(body.ServerId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }
}