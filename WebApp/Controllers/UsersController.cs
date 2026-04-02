using ApplicationLayer.Users.GetInfo;
using ApplicationLayer.Users.Search;
using Domain.Errors;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Authorize]
[Route("users")]
public sealed class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet("getInfo")]
    public async Task<IActionResult> GetInfo(CancellationToken ct)
    {
        try
        {
            Result<UserInfoDto> result =
                await mediator.Send(new GetInfoQuery(), ct);
            if (result.IsSuccess)
                return Ok(result.Value);
            return BadRequest(result.Error);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (EntityNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchUsers(
        [FromQuery] string username,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 100,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new SearchUsersQuery(username, skip, take), ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }
}