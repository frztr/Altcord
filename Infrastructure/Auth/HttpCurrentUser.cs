using System.Security.Claims;
using ApplicationLayer.Auth;
using Domain.Aggregates.User;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Auth;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public bool IsAuthenticated =>
        accessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

    public UserId? UserId
    {
        get
        {
            ClaimsPrincipal? principal = accessor.HttpContext?.User;
            if (principal?.Identity?.IsAuthenticated != true) return null;
            string? raw =
                principal.FindFirst("sub")?.Value ??
                principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(raw)) return null;
            return Guid.TryParse(raw, out var guid) ? new UserId(guid) : null;
        }
    }

    public UserId GetRequiredUserId() =>
        UserId ?? throw new UnauthorizedAccessException("Authenticated user id is required.");
}