using Domain.Aggregates.Client;

namespace Domain.Services.VoiceConnection;

/// <summary>
/// Контекст подключения к голосовой связи
/// </summary>
public class VoiceConnectionContext
{
    /// <summary>
    /// Текущее подключение клиента. Null, если в данный момент клиент никуда не подключен.
    /// </summary>
    public IVoiceConnection? PreviousConnection { get; }

    /// <summary>
    /// Целевое подключение клиента
    /// </summary>
    public IVoiceConnection TargetConnection { get; }

    /// <summary>
    /// Клиент, выполняющий подключение
    /// </summary>
    public Client Client { get; }

    /// <summary>
    /// Клиент, в данный момент подключённый к целевому голосовому чату
    /// </summary>
    public Client? PreviousClient { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="client"><see cref="Client"/></param>
    /// <param name="targetVoiceConnection"><see cref="TargetConnection"/></param>
    /// <param name="previousVoiceConnection"><see cref="PreviousConnection"/></param>
    /// <param name="previousClient"><see cref="PreviousClient"/></param>
    /// <exception cref="InvalidOperationException">Ошибки создания контекста</exception>
    public VoiceConnectionContext(
        Client client,
        IVoiceConnection targetVoiceConnection,
        IVoiceConnection? previousVoiceConnection,
        Client? previousClient)
    {
        ArgumentNullException.ThrowIfNull(client, nameof(client));
        ArgumentNullException.ThrowIfNull(targetVoiceConnection, nameof(targetVoiceConnection));
        if (previousVoiceConnection != null)
        {
            if (previousVoiceConnection.VoiceChat?.Id == targetVoiceConnection.VoiceChat?.Id)
                throw new InvalidOperationException("Previous and target are both the same voice chat.");
        }

        Client = client;
        PreviousConnection = previousVoiceConnection;
        TargetConnection = targetVoiceConnection;
        PreviousClient = previousClient;
    }
}
