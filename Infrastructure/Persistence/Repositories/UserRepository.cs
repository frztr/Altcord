using ApplicationLayer.Common;
using ApplicationLayer.Users.GetInfo;
using ApplicationLayer.Users.Search;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Persistence.Repositories;

public sealed class UserRepository(AppDbContext db, UserMapper userMapper)
    : IUserRepository, IUserFriendReadService, IUserSearchReadService
{
    public UserId GetNextId() => new(Guid.NewGuid());

    public User GetById(UserId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(User), id);

    private IIncludableQueryable<UserEntity, ICollection<UserServerMembershipEntity>> GetBaseScope()
    {
        return EntityFrameworkQueryableExtensions
            .Include<UserEntity, ICollection<UserServerMembershipEntity>>(EntityFrameworkQueryableExtensions
                .Include<UserEntity, ICollection<UserFriendRequestEntity>>(db.Users
                    .Include(x => x.Friends), x => x.FriendRequests), x => x.Servers);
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

    public async Task<IReadOnlyList<SimpleUserDto>> GetUserFriends(UserId userId, int skip = 0, int take = 100)
    {
        ArgumentNullException.ThrowIfNull(userId);
        bool userExists = await EntityFrameworkQueryableExtensions.AnyAsync(db.Users, u => u.Id == userId);
        if (!userExists)
            throw new EntityNotFoundException(typeof(User), userId);
        IQueryable<SimpleUserDto> friendsQuery = db.Set<UserFriendEntity>()
            .Where(friendship => friendship.UserId == userId)
            .Join(
                db.Users,
                friendship => friendship.FriendUserId,
                friend => friend.Id,
                (friendship, friend) => new SimpleUserDto(friend.Id.Value, friend.Name))
            .Skip(skip);

        friendsQuery = friendsQuery.Take(take > 100 ? 100 : take);

        IReadOnlyList<SimpleUserDto> friends = await friendsQuery.ToListAsync();
        return friends;
    }

    public async Task<ResultSet<SimpleUserDto>> FindByUsername(string username, int skip, int take)
    {
        ArgumentNullException.ThrowIfNull(username);
        IQueryable<UserEntity> baseQuery = db.Users
            .AsNoTracking()
            .Where(user => user.Name.StartsWith(username));
        int totalCount = await baseQuery.CountAsync();
        List<SimpleUserDto> userList = await baseQuery
            .OrderBy(user => user.Name)
            .ThenBy(user => user.Id)
            .Skip(skip)
            .Take(take)
            .Select(user => new SimpleUserDto(user.Id.Value, user.Name))
            .ToListAsync();
        return new ResultSet<SimpleUserDto>(userList, totalCount);
    }
}