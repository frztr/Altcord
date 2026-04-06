namespace ApplicationLayer.Server.Get;

public sealed record ServerDetailsDto(
    Guid Id,
    string Name,
    List<TextChannelDetailsDto> TextChannels,
    List<VoiceChannelDetailsDto> VoiceChannels
);