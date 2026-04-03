using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.Create;

public sealed record CreateServerCommand(string Name) : IRequest<Result<CreatedServerDto>>, IAuthenticatedRequest;
