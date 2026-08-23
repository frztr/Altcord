using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для управления <see cref="IRoom"/>
/// </summary>
public interface IRoomRepository : IRepository<RoomId, IRoom>
{
    /// <summary>
    /// Сгенерировать идентификатор для группы
    /// </summary>
    /// <returns>идентификатор группы</returns>
    public GroupId GetNextGroupId();

    /// <summary>
    /// Сгенерировать идентификатор для диалога
    /// </summary>
    /// <returns>идентификатор диалога</returns>
    public DialogueId GetNextDialogueId();

    /// <summary>
    /// Найти комнату по GUID-идентификатору
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public IRoom? FindRoomByGuid(Guid id);
}
