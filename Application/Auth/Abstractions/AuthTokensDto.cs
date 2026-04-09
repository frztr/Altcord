namespace ApplicationLayer.Auth.Abstractions;

public sealed record AuthTokensDto(string AccessToken, string RefreshToken, DateTime? ExpiresAtUtc);