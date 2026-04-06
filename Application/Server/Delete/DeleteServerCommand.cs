using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.Delete;

public sealed record DeleteServerCommand(Guid ServerId) : IRequest<Result>, IAuthenticatedRequest;