namespace Infrastructure.Persistence.Entities;

public class GroupEntity : RoomEntity
{
    public ICollection<GroupUserEntity> Users { get; set; } = new List<GroupUserEntity>();
}