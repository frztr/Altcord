namespace Domain.Services.GroupManagement;

/// <summary>
/// Результат выхода пользователя из группы
/// </summary>
/// <param name="ShouldDeleteGroup">флаг, необходимо ли удалить саму группу после выхода пользователя из группы</param>
public sealed record LeaveGroupResult(bool ShouldDeleteGroup);
