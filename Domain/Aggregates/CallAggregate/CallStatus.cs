namespace Domain.Aggregates.CallAggregate;

/// <summary>
/// Статус звонка
/// </summary>
public enum CallStatus
{
    IDLE,
    ACTIVE,
    ENDED
}