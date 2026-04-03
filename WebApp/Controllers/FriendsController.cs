using ApplicationLayer.Friends.AcceptFriendRequest;
using ApplicationLayer.Friends.CancelFriendRequest;
using ApplicationLayer.Friends.DeclineFriendRequest;
using ApplicationLayer.Friends.Get;
using ApplicationLayer.Friends.GetRequests;
using ApplicationLayer.Friends.RemoveFriend;
using ApplicationLayer.Friends.SendRequest;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Authorize]
[Route("friends")]
public sealed class FriendsController(IMediator mediator) : ControllerBase
{
    [HttpGet("get")]
    public async Task<IActionResult> Get(
        [FromQuery] int skip = 0,
        [FromQuery] int take = 100,
        CancellationToken ct = default
    )
    {
        var result =
            await mediator.Send(new GetFriendsQuery(skip, take), ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }

    public sealed record SendFriendRequestRequest(Guid ToUserId);

    [HttpPost("sendRequest")]
    public async Task<IActionResult> SendFriendRequest([FromBody] SendFriendRequestRequest body, CancellationToken ct)
    {
        Result result = await mediator.Send(new SendFriendRequestCommand(body.ToUserId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }

    public sealed record RemoveFriendRequest(Guid OtherUserId);

    [HttpPost("delete")]
    public async Task<IActionResult> RemoveFriend([FromBody] RemoveFriendRequest body, CancellationToken ct)
    {
        Result result = await mediator.Send(new RemoveFriendCommand(body.OtherUserId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }

    public sealed record AcceptFriendRequestRequest(Guid FromUserId);

    [HttpPost("acceptInvite")]
    public async Task<IActionResult> AcceptFriendRequest([FromBody] AcceptFriendRequestRequest body,
        CancellationToken ct)
    {
        Result result = await mediator.Send(new AcceptFriendRequestCommand(body.FromUserId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }

    public sealed record DeclineFriendRequestDto(Guid FromUserId);

    [HttpPost("declineInvite")]
    public async Task<IActionResult> DeclineFriendRequest([FromBody] DeclineFriendRequestDto body,
        CancellationToken ct)
    {
        Result result = await mediator.Send(new DeclineFriendRequestCommand(body.FromUserId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }

    public sealed record CancelOutgoingFriendRequestRequest(Guid ToUserId);

    [HttpPost("cancelInvite")]
    public async Task<IActionResult> CancelOutgoingFriendRequest([FromBody] CancelOutgoingFriendRequestRequest body,
        CancellationToken ct)
    {
        Result result = await mediator.Send(new CancelFriendRequestCommand(body.ToUserId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetFriendRequests(CancellationToken ct)
    {
        Result<FriendRequestsDto> result = await mediator.Send(new GetFriendRequestsQuery(), ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }
}