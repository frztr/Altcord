using Domain.Aggregates.Client;
using Domain.Entities.VoiceChat;
using Domain.Events;
using Domain.Events.VoiceChannel;
using Domain.Repositories;
using Domain.Services.VoiceChatConnection;
using Domain.Utils;

namespace Domain.Services.VoiceChatConnectionService;

/// <summary>
/// Сервис для подключения к голосовому чату
/// </summary>
public class VoiceChatConnectionService
{
    /// <summary>
    /// Подключить клиент пользователя к голосовому чату
    /// </summary>
    /// <param name="connectionContext">контекст подключения к голосовому чату</param>
    public Result Connect(VoiceChatConnectionContext connectionContext)
    {
        ArgumentNullException.ThrowIfNull(connectionContext);

        if (connectionContext.OldClient != null)
        {
            Result disconnectionResult = Disconnect(new VoiceChatDisconnectionContext(connectionContext.VoiceChat,
                connectionContext.OldClient));
            if (disconnectionResult.IsFailure)
                return Result.Failure("Не получилось отключить другой клиент пользователя от голосового чата");
        }

        Result connectionResult = connectionContext.VoiceChat.Connect(connectionContext.Client);
        if (connectionResult.IsFailure)
            return connectionResult;
        connectionContext.Client.VoiceChatId = connectionContext.VoiceChat.Id;

        DomainEventPublisher.Publish(
            new VoiceChatConnectionStateEvent(
                connectionContext.VoiceChat.Id,
                connectionContext.Client.Id,
                VoiceChatConnectionState.CONNECTED
            )
        );
        return Result.Success();
    }

    /// <summary>
    /// Отключение клиента пользователя от голосового чата
    /// </summary>
    /// <param name="disconnectionContext">контекст отключения от голосового чата</param>
    /// <returns>результат отключения от голосового чата</returns>
    public Result Disconnect(VoiceChatDisconnectionContext disconnectionContext)
    {
        ArgumentNullException.ThrowIfNull(disconnectionContext);
        Result disconnectResult = disconnectionContext.VoiceChat.Disconnect(disconnectionContext.Client);
        if (disconnectResult.IsFailure)
            return disconnectResult;
        disconnectionContext.Client.VoiceChatId = null;

        DomainEventPublisher.Publish(
            new VoiceChatConnectionStateEvent(
                disconnectionContext.VoiceChat.Id,
                disconnectionContext.Client.Id,
                VoiceChatConnectionState.DISCONNECTED
            )
        );
        return Result.Success();
    }
}
