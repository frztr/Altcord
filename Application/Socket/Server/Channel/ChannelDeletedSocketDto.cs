namespace ApplicationLayer.Socket.Server.Channel;

public sealed record ChannelDeletedSocketDto(
    Guid ChannelId,
    Guid ServerId);