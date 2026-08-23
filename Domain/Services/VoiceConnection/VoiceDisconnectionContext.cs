using Domain.Aggregates.Client;

namespace Domain.Services.VoiceConnection;

/// <summary>
/// Контекст отключения от целевого голосового подключения
/// </summary>
public class VoiceDisconnectionContext
{
    /// <summary>
    /// Целевое подключение клиента
    /// </summary>
    public IVoiceConnection TargetConnection { get; }

    /// <summary>
    /// Клиент, выполняющий подключение
    /// </summary>
    public Client Client { get; }

    /// <summary>
    /// Конструктор контекста
    /// </summary>
    /// <param name="targetConnection"><see cref="TargetConnection"/></param>
    /// <param name="client"><see cref="Client"/></param>
    public VoiceDisconnectionContext(IVoiceConnection targetConnection, Client client)
    {
        ArgumentNullException.ThrowIfNull(targetConnection);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(targetConnection.VoiceChat);

        TargetConnection = targetConnection;
        Client = client;
    }
}
