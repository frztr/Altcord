using ApplicationLayer.Auth.Abstractions;
using ApplicationLayer.Auth.Login;
using ApplicationLayer.Auth.Signup;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

public sealed record AuthRequest(string Name, string Password);

[ApiController]
[Route("auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("signup")]
    public async Task<IActionResult> Signup([FromBody] AuthRequest request, CancellationToken ct)
    {
        Result<AuthTokensDto> result = await mediator.Send(new SignupCommand(request.Name, request.Password), ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequest request, CancellationToken ct)
    {
        Result<AuthTokensDto> result = await mediator.Send(new LoginCommand(request.Name, request.Password), ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return Unauthorized(new { error = result.Error });
    }
}