using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.VoiceChannels.Create;

public sealed record CreateVoiceChannelCommand(
    Guid ServerId,
    string Name,
    bool IsPrivate = false
) : IRequest<Result<CreatedVoiceChannelDto>>, IAuthenticatedRequest;