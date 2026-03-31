using Domain.Aggregates.Chat;
using Domain.Entities;

namespace Domain.Aggregates.Room;

/// <summary>
/// Идентификатор комнаты
/// </summary>
public abstract class RoomId : GuidIdentity, IChatId
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">Идентификатор</param>
    protected RoomId(Guid id) : base(id)
    {
    }
}
