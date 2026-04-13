namespace ApplicationLayer.Socket.Server.Channel;

public sealed record ChannelCreatedSocketDto(
    Guid Id,
    string Name,
    Guid ServerId,
    bool IsPrivate,
    string ChannelType);