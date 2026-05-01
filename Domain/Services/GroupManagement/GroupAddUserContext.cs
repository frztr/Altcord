using Domain.Aggregates.Group;
using Domain.Aggregates.User;

namespace Domain.Services.GroupManagement;

public sealed class GroupAddUserContext
{
    public Group Group { get; }
    public User Actor { get; }
    public User AddedUser { get; }
    public GroupAddUserContext(
        Group group,
        User actor,
        User addedUser)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(addedUser);
        Group = group;
        Actor = actor;
        AddedUser = addedUser;
    }
}
