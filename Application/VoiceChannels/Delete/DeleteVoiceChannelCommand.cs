using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.VoiceChannels.Delete;

public sealed record DeleteVoiceChannelCommand(Guid VoiceChannelId)
    : IRequest<Result>, IAuthenticatedRequest;