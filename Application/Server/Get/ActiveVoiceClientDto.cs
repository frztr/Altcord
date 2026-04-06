namespace ApplicationLayer.Server.Get;

public sealed record ActiveVoiceClientDto(
    Guid Id,
    Guid UserId,
    string Name,
    string Avatar
);