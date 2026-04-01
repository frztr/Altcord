using ApplicationLayer.Users.GetInfo;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Persistence.Repositories;

public sealed class UserRepository(AppDbContext db, UserMapper userMapper) : IUserRepository, IUserFriendReadService
{
    public UserId GetNextId() => new(Guid.NewGuid());

    public User GetById(UserId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(User), id);

    private IIncludableQueryable<UserEntity, ICollection<UserServerMembershipEntity>> GetBaseScope()
    {
        return EntityFrameworkQueryableExtensions
            .Include<UserEntity, ICollection<UserServerMembershipEntity>>(db.Users
                .Include(x => x.Friends)
                .Include(x => x.FriendRequests), x => x.Servers);
    }

    public User? FindById(UserId id)
    {
        UserEntity? entity = GetBaseScope().FirstOrDefault(x => x.Id.Equals(id));
        if (entity is null) return null;
        return userMapper.ToDomain(
            entity,
            entity.Friends,
            entity.FriendRequests.Where(x => x.Direction == FriendRequestDirectionEntity.Incoming),
            entity.FriendRequests.Where(x => x.Direction == FriendRequestDirectionEntity.Outgoing),
            entity.Servers
        );
    }

    public IEnumerable<User> GetAllById(IEnumerable<UserId> ids)
    {
        List<UserEntity> entities = GetBaseScope().Where(x => ids.ToHashSet().Contains(x.Id)).ToList();
        return entities.Select(e =>
            userMapper.ToDomain(e, e.Friends,
                e.FriendRequests.Where(x => x.Direction == FriendRequestDirectionEntity.Incoming),
                e.FriendRequests.Where(x => x.Direction == FriendRequestDirectionEntity.Outgoing),
                e.Servers));
    }

    public void Add(User aggregate)
    {
        UserEntity entity = userMapper.ToEntity(
            aggregate,
            aggregate.Friends.Select(fid => new UserFriendEntity { UserId = aggregate.Id, FriendUserId = fid }),
            aggregate.IncomingRequests.Select(uid => new UserFriendRequestEntity
                { UserId = aggregate.Id, OtherUserId = uid, Direction = FriendRequestDirectionEntity.Incoming }),
            aggregate.OutcomingRequests.Select(uid => new UserFriendRequestEntity
                { UserId = aggregate.Id, OtherUserId = uid, Direction = FriendRequestDirectionEntity.Outgoing }),
            aggregate.Servers.Select(sid => new UserServerMembershipEntity { UserId = aggregate.Id, ServerId = sid })
        );
        db.Users.Add(entity);
        db.SaveChanges();
    }

    public void Delete(User aggregate)
    {
        UserEntity? entity = db.Users.FirstOrDefault(x => x.Id.Equals(aggregate.Id));
        if (entity is null) return;
        db.Users.Remove(entity);
        db.SaveChanges();
    }

    public void Save(User aggregate)
    {
        UserEntity? existing = GetBaseScope().FirstOrDefault(x => x.Id.Equals(aggregate.Id));
        if (existing is null) throw new EntityNotFoundException(typeof(User), aggregate.Id);
        userMapper.ApplyToTracked(aggregate, existing);
        db.SaveChanges();
    }

    public async Task<IReadOnlyList<SimpleUserDto>> GetUserFriends(UserId userId)
    {
        ArgumentNullException.ThrowIfNull(userId);
        bool userExists = await db.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            throw new EntityNotFoundException(typeof(User), userId);
        IReadOnlyList<SimpleUserDto> friends = await db.Set<UserFriendEntity>()
            .Where(friendship => friendship.UserId == userId)
            .Join(
                db.Users,
                friendship => friendship.FriendUserId,
                friend => friend.Id,
                (friendship, friend) => new SimpleUserDto(friend.Id.Value, friend.Name))
            .ToListAsync();
        return friends;
    }
}