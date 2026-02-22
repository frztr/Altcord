using Domain.Aggregates.Room;

namespace Domain.Aggregates.Group;

/// <summary>
/// Идентификатор группы
/// </summary>
public class GroupId : RoomId
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">идентификатор</param>
    public GroupId(Guid id) : base(id)
    {
    }
}

