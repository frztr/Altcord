using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Group.Leave;

public sealed record LeaveGroupCommand(Guid GroupId) : IRequest<Result>, IAuthenticatedRequest;