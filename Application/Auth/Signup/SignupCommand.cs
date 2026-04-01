using ApplicationLayer.Auth.Abstractions;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Auth.Signup;

public sealed record SignupCommand(string Name, string Password)
    : IRequest<Result<AuthTokensDto>>;