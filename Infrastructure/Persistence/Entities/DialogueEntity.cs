namespace Infrastructure.Persistence.Entities;

public class DialogueEntity : RoomEntity
{
    public ICollection<DialogueUserEntity> Users { get; set; } = new List<DialogueUserEntity>();
}