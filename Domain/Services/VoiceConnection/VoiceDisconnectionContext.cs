using Domain.Aggregates.Client;

namespace Domain.Services.VoiceConnection;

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

    public VoiceDisconnectionContext(IVoiceConnection targetConnection, Client client)
    {
        ArgumentNullException.ThrowIfNull(targetConnection);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(targetConnection.VoiceChat);

        TargetConnection = targetConnection;
        Client = client;
    }
}
