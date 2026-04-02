using ApplicationLayer.Users.GetInfo;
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
}