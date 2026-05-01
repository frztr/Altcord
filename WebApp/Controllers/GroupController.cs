using ApplicationLayer.Group.AddUser;
using ApplicationLayer.Group.Create;
using ApplicationLayer.Group.Leave;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Authorize]
[Route("group")]
public sealed class GroupController(IMediator mediator) : ControllerBase
{
    public sealed record CreateGroupRequest(List<Guid> UserIds);
    
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateGroupRequest body, CancellationToken ct)
    {
        if (body is null)
            return BadRequest(new { error = "Body is required." });
        Result<CreateGroupResultDto> result = await mediator.Send(
            new CreateGroupCommand(body.UserIds ?? []),
            ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }
    
    public sealed record LeaveGroupRequest(Guid GroupId);
    
    [HttpPost("leave")]
    public async Task<IActionResult> Leave([FromBody] LeaveGroupRequest body, CancellationToken ct)
    {
        if (body is null)
            return BadRequest(new { error = "Body is required." });
        Result result = await mediator.Send(new LeaveGroupCommand(body.GroupId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }
    
    public sealed record AddUserRequest(Guid GroupId, Guid UserId);
    
    [HttpPost("addUser")]
    public async Task<IActionResult> AddUser([FromBody] AddUserRequest body, CancellationToken ct)
    {
        if (body is null)
            return BadRequest(new { error = "Body is required." });
        Result result = await mediator.Send(new AddUserToGroupCommand(body.GroupId, body.UserId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }
}