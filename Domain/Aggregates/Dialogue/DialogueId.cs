using Domain.Aggregates.Room;

namespace Domain.Aggregates.Dialogue;

/// <summary>
/// Идентификатор диалога
/// </summary>
public class DialogueId : RoomId
{
    /// <inheritdoc />
    public DialogueId(Guid id) : base(id)
    {
    }
}
