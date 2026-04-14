using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.Leave;

public sealed record LeaveServerCommand(Guid ServerId) : IRequest<Result>, IAuthenticatedRequest;