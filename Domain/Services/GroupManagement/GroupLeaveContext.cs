using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Services.RoomCalling;

namespace Domain.Services.GroupManagement;

public sealed class GroupLeaveContext
{
    public Group Group { get; }

    public User Actor { get; }

    public RoomDisconnectionContext? ActiveCallDisconnectionContext { get; }

    public GroupLeaveContext(
        Group group,
        User actor,
        RoomDisconnectionContext? activeCallDisconnectionContext
    )
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(actor);
        if (activeCallDisconnectionContext is not null)
        {
            if (!Equals(group, activeCallDisconnectionContext.Room))
                throw new ArgumentException("Переданный контекст отключения от активного звонка не соответствует группе.", nameof(activeCallDisconnectionContext.ActiveCall));

            if (!Equals(activeCallDisconnectionContext.Client.UserId, actor.Id))
                throw new ArgumentException(
                    "Клиент активного звонка должен принадлежать пользователю, покидающему группу.",
                    nameof(activeCallDisconnectionContext.Client));
        }

        Group = group;
        Actor = actor;
        ActiveCallDisconnectionContext = activeCallDisconnectionContext;
    }
}
