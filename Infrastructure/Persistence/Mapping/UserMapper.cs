using Domain.Aggregates.User;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public sealed class UserMapper
{
    public UserEntity ToEntity(
        User domain,
        IEnumerable<UserFriendEntity> friends,
        IEnumerable<UserFriendRequestEntity> incoming,
        IEnumerable<UserFriendRequestEntity> outgoing,
        IEnumerable<UserServerMembershipEntity> memberships)
    {
        return new UserEntity
        {
            Id = domain.Id,
            Name = domain.Name,
            Avatar = domain.Avatar,
            Friends = friends.ToList(),
            FriendRequests = incoming.Union(outgoing).ToList(),
            Servers = memberships.ToList()
        };
    }

    public User ToDomain(
        UserEntity entity,
        IEnumerable<UserFriendEntity> friends,
        IEnumerable<UserFriendRequestEntity> incoming,
        IEnumerable<UserFriendRequestEntity> outgoing,
        IEnumerable<UserServerMembershipEntity> memberships)
    {
        return User.Create(
            entity.Id,
            entity.Name,
            entity.Avatar,
            friends.Select(x => x.FriendUserId).ToList(),
            incoming.Select(x => x.OtherUserId).ToList(),
            outgoing.Select(x => x.OtherUserId).ToList(),
            memberships.Select(x => x.ServerId).ToList()
        ).UnwrapOrThrow("User");
    }

    public void ApplyToTracked(User domain, UserEntity entity)
    {
        entity.Name = domain.Name;
        entity.Avatar = domain.Avatar;
        entity.Friends = domain.Friends
            .Select(fid => new UserFriendEntity { UserId = domain.Id, FriendUserId = fid }).ToList();
        List<UserFriendRequestEntity> incomingRequests = domain.IncomingRequests
            .Select(uid => new UserFriendRequestEntity
                { UserId = domain.Id, OtherUserId = uid, Direction = FriendRequestDirectionEntity.Incoming })
            .ToList();
        List<UserFriendRequestEntity> outcomingRequests = domain.OutcomingRequests
            .Select(uid => new UserFriendRequestEntity
                { UserId = domain.Id, OtherUserId = uid, Direction = FriendRequestDirectionEntity.Outgoing })
            .ToList();
        entity.FriendRequests = incomingRequests.Union(outcomingRequests).ToList();
        entity.Servers = domain.Servers
            .Select(sid => new UserServerMembershipEntity { UserId = domain.Id, ServerId = sid }).ToList();
    }
}