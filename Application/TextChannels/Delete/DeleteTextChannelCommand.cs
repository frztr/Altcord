using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.TextChannels.Delete;

public sealed record DeleteTextChannelCommand(Guid TextChannelId)
    : IRequest<Result>, IAuthenticatedRequest;