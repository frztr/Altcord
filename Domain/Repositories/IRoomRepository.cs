using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;

namespace Domain.Repositories;

public interface IRoomRepository : IRepository<RoomId, IRoom>
{
    public GroupId GetNextGroupId();

    public DialogueId GetNextDialogueId();

    public IRoom? FindRoomByGuid(Guid id);
}
