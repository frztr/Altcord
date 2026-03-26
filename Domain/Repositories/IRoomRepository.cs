using Domain.Aggregates.Room;

namespace Domain.Repositories;

public interface IRoomRepository : IRepository<RoomId, Room>
{
}
