using Domain.Aggregates.Server;
using Domain.Entities.Channel;

namespace Domain.Events.TextChannel;

/// <summary>
/// Тип созданного канала
/// </summary>
public enum ChannelCreatedEventChannelType
{
    /// <summary>
    /// Текстовый канал
    /// </summary>
    Textchannel,
    /// <summary>
    /// Голосовой канал
    /// </summary>
    Voicechannel
}

/// <summary>
/// Событие создания канала
/// </summary>
/// <param name="ServerId">идентификатор сервера</param>
/// <param name="ChannelId">идентификатор канала</param>
/// <param name="Name">название канала</param>
/// <param name="IsPrivate">является ли канал частным</param>
/// <param name="ChannelType"></param>
public sealed record ChannelCreatedEvent(
    ServerId ServerId,
    IChannelId ChannelId,
    string Name,
    bool IsPrivate,
    ChannelCreatedEventChannelType ChannelType) : IDomainEvent;
