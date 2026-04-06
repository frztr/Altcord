namespace ApplicationLayer.TextChannels.Create;

public sealed record CreatedTextChannelDto(
    Guid Id,
    string Name,
    Guid ServerId,
    bool IsPrivate
);