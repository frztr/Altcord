using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.Get;

public sealed record GetServerQuery(Guid ServerId)
    : IRequest<Result<ServerDetailsDto>>, IAuthenticatedRequest;