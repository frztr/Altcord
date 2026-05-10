using ApplicationLayer.DTO;

namespace ApplicationLayer.Socket.Voice;

public sealed record VoiceChatConnectionStateSocketDto(
    Guid VoiceChatId,
    Guid ClientId,
    SimpleUserDto User,
    string State
);