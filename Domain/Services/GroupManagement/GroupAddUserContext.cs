using Domain.Aggregates.Group;
using Domain.Aggregates.User;

namespace Domain.Services.GroupManagement;

/// <summary>
/// Контекст добавления пользователя в группу
/// </summary>
public sealed class GroupAddUserContext
{
    /// <summary>
    /// Группа
    /// </summary>
    public Group Group { get; }

    /// <summary>
    /// Пользователь, добавляющий нового участника в группу
    /// </summary>
    public User Actor { get; }

    /// <summary>
    /// Добавляемый пользователь
    /// </summary>
    public User AddedUser { get; }

    /// <summary>
    /// Конструктор контекста
    /// </summary>
    /// <param name="group"><see cref="Group"/></param>
    /// <param name="actor"><see cref="Actor"/></param>
    /// <param name="addedUser"><see cref="AddedUser"/></param>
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
