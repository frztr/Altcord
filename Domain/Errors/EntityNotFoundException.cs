using Domain.Entities;

namespace Domain.Errors;

/// <summary>
/// Класс ошибки для ненайденной сущности
/// </summary>
public class EntityNotFoundException(Type entityType, IIdentity entityId) : Exception(string.Format(
    EntityNotFoundMessage,
    entityType, entityId))
{
    /// <summary>
    /// Текст ошибки ненайденной сущности
    /// </summary>
    private static readonly string EntityNotFoundMessage = "Сущность типа ${0} с id = (${1}) не найдена.";

    /// <summary>
    /// Идентификатор сущности
    /// </summary>
    public IIdentity EntityId { get; } = entityId;

    /// <summary>
    /// Тип сущности
    /// </summary>
    public Type EntityType { get; } = entityType;
}
