using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Group.AddUser;

public sealed record AddUserToGroupCommand(
    Guid GroupId,
    Guid UserId
) : IRequest<Result>, IAuthenticatedRequest;