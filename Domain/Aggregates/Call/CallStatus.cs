namespace Domain.Aggregates.Call;

/// <summary>
/// Статус звонка
/// </summary>
public enum CallStatus
{
    IDLE,
    ACTIVE,
    ENDED
}