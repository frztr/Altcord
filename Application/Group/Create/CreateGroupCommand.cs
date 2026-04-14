using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Group.Create;

public sealed record CreateGroupCommand(
    IReadOnlyList<Guid> UserIds
) : IRequest<Result<CreateGroupResultDto>>, IAuthenticatedRequest;