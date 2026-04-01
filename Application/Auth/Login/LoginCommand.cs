using ApplicationLayer.Auth.Abstractions;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Auth.Login;

public sealed record LoginCommand(string Name, string Password)
    : IRequest<Result<AuthTokensDto>>;