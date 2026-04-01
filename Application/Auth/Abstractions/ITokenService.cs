using Domain.Aggregates.User;

namespace ApplicationLayer.Auth.Abstractions;

public interface ITokenService
{
    AuthTokensDto CreateTokens(UserId userId);
}