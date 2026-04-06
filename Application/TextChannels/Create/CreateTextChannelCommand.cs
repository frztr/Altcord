using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.TextChannels.Create;

public sealed record CreateTextChannelCommand(
    Guid ServerId,
    string Name,
    bool IsPrivate = false
) : IRequest<Result<CreatedTextChannelDto>>, IAuthenticatedRequest;