using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Services.RoomCalling;

namespace Domain.Services.GroupManagement;

/// <summary>
/// Контекст покидания группы пользователем
/// </summary>
public sealed class GroupLeaveContext
{
    /// <summary>
    /// Группа, которую покидает пользователь
    /// </summary>
    public Group Group { get; }

    /// <summary>
    /// Пользователь, покидающий группу
    /// </summary>
    public User Actor { get; }

    /// <summary>
    /// Активный звонок группы
    /// </summary>
    public RoomDisconnectionContext? ActiveCallDisconnectionContext { get; }

    /// <summary>
    /// Конструктор контекста
    /// </summary>
    /// <param name="group"><see cref="Group"/></param>
    /// <param name="actor"><see cref="Actor"/></param>
    /// <param name="activeCallDisconnectionContext"><see cref="ActiveCallDisconnectionContext"/></param>
    /// <exception cref="ArgumentException">ошибки при предоставлении аргументов</exception>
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
