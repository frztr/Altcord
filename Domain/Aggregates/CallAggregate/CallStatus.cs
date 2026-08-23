namespace Domain.Aggregates.CallAggregate;

/// <summary>
/// Статус звонка
/// </summary>
public enum CallStatus
{
    /// <summary>
    /// Ожидает начала
    /// </summary>
    Idle,
    /// <summary>
    /// Активен
    /// </summary>
    Active,
    /// <summary>
    /// Закончен
    /// </summary>
    Ended
}
