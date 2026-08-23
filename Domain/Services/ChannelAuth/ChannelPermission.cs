namespace Domain.Services.ChannelAuth;

/// <summary>
/// Разрешение пользователя в канале
/// </summary>
public enum ChannelPermission
{
    /// <summary>
    /// Отправка сообщений
    /// </summary>
    SendingMessages,
    /// <summary>
    /// Управление сообщениями
    /// </summary>
    ManagingMessages
}
