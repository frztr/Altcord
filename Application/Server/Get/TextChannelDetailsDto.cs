namespace ApplicationLayer.Server.Get;

public sealed record TextChannelDetailsDto(
    Guid Id,
    string Name,
    bool IsPrivate
);