namespace ApplicationLayer.Server.Get;

public sealed record VoiceChannelDetailsDto(
    Guid Id,
    string Name,
    bool IsPrivate,
    List<ActiveVoiceClientDto> ActiveClients
);