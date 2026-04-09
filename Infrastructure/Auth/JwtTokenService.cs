using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ApplicationLayer.Auth.Abstractions;
using Domain.Aggregates.User;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace Infrastructure.Auth;

public sealed class JwtTokenService : ITokenService
{
    private readonly JwtOptions options;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        this.options = options.Value;
    }

    public AuthTokensDto CreateTokens(UserId userId)
    {
        DateTime now = DateTime.UtcNow;
        DateTime? accessExpiresAt = null;
        if (options.AccessTokenMinutes > 0)
        {
            accessExpiresAt = now.AddMinutes(options.AccessTokenMinutes);
        }

        Claim[] claims =
        [
            new Claim(JwtRegisteredClaimNames.Sub, userId.Value.ToString()),
            new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString())
        ];
        SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key));
        SigningCredentials creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        JwtSecurityToken token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            notBefore: now,
            expires: accessExpiresAt,
            signingCredentials: creds);

        string accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        string refreshToken = GenerateRefreshToken();
        return new AuthTokensDto(accessToken, refreshToken, accessExpiresAt);
    }

    private static string GenerateRefreshToken()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }
}