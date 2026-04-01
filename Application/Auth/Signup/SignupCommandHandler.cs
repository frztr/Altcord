using ApplicationLayer.Auth.Abstractions;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Auth.Signup;

public sealed class SignupCommandHandler(
    IUserRepository userRepository,
    IUserCredentialsRepository credentialsRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService
) : IRequestHandler<SignupCommand, Result<AuthTokensDto>>
{
    public Task<Result<AuthTokensDto>> Handle(SignupCommand request, CancellationToken ct)
    {
        if (credentialsRepository.ExistsByLogin(request.Name))
            return Task.FromResult(Result<AuthTokensDto>.Failure("Login already exists."));
        var userId = userRepository.GetNextId();
        var userResult = User.Create(userId, request.Name);
        if (userResult.IsFailure)
            return Task.FromResult(Result<AuthTokensDto>.Failure(userResult.Error));
        userRepository.Add(userResult.Value);
        var passwordHash = passwordHasher.Hash(request.Password);
        credentialsRepository.Add(new UserCredentials(userId, request.Name, passwordHash));
        var tokens = tokenService.CreateTokens(userId);
        return Task.FromResult(Result<AuthTokensDto>.Success(tokens));
    }
}