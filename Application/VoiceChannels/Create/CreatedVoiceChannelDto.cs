namespace ApplicationLayer.VoiceChannels.Create;

public sealed record CreatedVoiceChannelDto(
    Guid Id,
    string Name,
    Guid ServerId,
    bool IsPrivate
);