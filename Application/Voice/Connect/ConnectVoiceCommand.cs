using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Voice.Connect;

public sealed record ConnectVoiceCommand(
    Guid ClientId,
    Guid VoiceChatId
) : IRequest<Result<ConnectVoiceResponse>>, IAuthenticatedRequest;