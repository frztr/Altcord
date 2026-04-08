using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public class GroupMapper
{
    public GroupEntity ToEntity(Group domain) => new()
    {
        Id = domain.Id.Value,
        ActiveCallId = domain.ActiveCallId,
        Users = domain.Users
            .Select(u => new GroupUserEntity
            {
                UserId = u,
                GroupId = domain.Id.Value
            })
            .ToList()
    };

    public Group ToDomain(GroupEntity entity)
    {
        return Group.Rehydrate(
            new GroupId(entity.Id),
            entity.Users.Select(x => x.UserId).ToList(),
            entity.ActiveCallId
        ).UnwrapOrThrow("Group");
    }

    public void ApplyToTracked(Group domain, GroupEntity tracked)
    {
        tracked.ActiveCallId = domain.ActiveCallId;
        HashSet<UserId> desired = domain.Users.ToHashSet();
        List<GroupUserEntity> existing = tracked.Users.ToList();
        foreach (GroupUserEntity row in existing.Where(x => !desired.Contains(x.UserId)))
        {
            tracked.Users.Remove(row);
        }

        foreach (UserId userId in desired.Where(x => existing.All(e => !e.UserId.Equals(x))))
        {
            tracked.Users.Add(new GroupUserEntity
            {
                UserId = userId,
                GroupId = domain.Id.Value
            });
        }
    }
}