using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Voice.Disconnect;

public sealed record DisconnectVoiceCommand(
    Guid ClientId
) : IRequest<Result>, IAuthenticatedRequest;