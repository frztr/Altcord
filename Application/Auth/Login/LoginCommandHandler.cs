using ApplicationLayer.Auth.Abstractions;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Auth.Login;

public sealed class LoginCommandHandler(
    IUserCredentialsRepository credentialsRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService
) : IRequestHandler<LoginCommand, Result<AuthTokensDto>>
{
    public Task<Result<AuthTokensDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        UserCredentials? credentials = credentialsRepository.FindByLogin(request.Name);
        if (credentials is null)
            return Task.FromResult(Result<AuthTokensDto>.Failure("Invalid login or password."));
        bool isValid = passwordHasher.Verify(request.Password, credentials.PasswordHash);
        if (!isValid)
            return Task.FromResult(Result<AuthTokensDto>.Failure("Invalid login or password."));
        AuthTokensDto tokens = tokenService.CreateTokens(credentials.UserId);
        return Task.FromResult(Result<AuthTokensDto>.Success(tokens));
    }
}