using Domain.Aggregates.Room;

namespace Domain.Aggregates.Dialogue;

public class DialogueId : RoomId
{
    public DialogueId(Guid id) : base(id)
    {
    }
}
