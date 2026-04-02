using ApplicationLayer.Friends.Get;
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
}