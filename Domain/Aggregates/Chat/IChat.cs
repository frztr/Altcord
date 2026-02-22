using Domain.Entities;

namespace Domain.Aggregates.Chat;

/// <summary>
/// Идентификатор <see cref="IChat"/>
/// </summary>
public interface IChatId : IIdentity<Guid>
{
}

/// <summary>
/// Интерфейс сущности обладающей функционалом чата
/// </summary>
public interface IChat
{
    /// <summary>
    /// Идентификатор чата
    /// </summary>
    IChatId ChatId { get; }
}