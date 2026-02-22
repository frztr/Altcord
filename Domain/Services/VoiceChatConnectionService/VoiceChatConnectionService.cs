using Domain.Aggregates.Client;
using Domain.Entities.VoiceChat;
using Domain.Events;
using Domain.Repositories;
using Domain.Utils;

namespace Domain.Services.VoiceChatConnectionService;

/// <summary>
/// Сервис для подключения к голосовому чату
/// </summary>
/// <param name="clientRepository"></param>
/// <param name="voiceChatRepository"></param>
public class VoiceChatConnectionService(
    IClientRepository clientRepository,
    IVoiceChatRepository voiceChatRepository
)
{
    /// <summary>
    /// Подключить клиент пользователя к голосовому чату
    /// </summary>
    /// <param name="voiceChat">голосовой чат</param>
    /// <param name="client">клиент</param>
    public Result Connect(IVoiceChat voiceChat, Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(voiceChat);
        if (client.VoiceChatId != null && voiceChat.Id != client.VoiceChatId)
        {
            var oldChat = voiceChatRepository.GetById(client.VoiceChatId);
            Result disconnectionResult = Disconnect(oldChat, client);
            if (disconnectionResult.IsSuccess)
            {
                DomainEventPublisher.Publish(
                    new VoiceChatConnectionStateEvent(
                        oldChat.Id,
                        client.Id,
                        VoiceChatConnectionState.DISCONNECTED
                    )
                );
            }
        }

        var oldMember = voiceChat.Clients.FirstOrDefault(x => client.UserId.Equals(x.UserId));
        if (oldMember != null)
        {
            var oldClient = clientRepository.GetById(oldMember.ClientId);
            Result disconnectionResult = Disconnect(voiceChat, oldClient);
            if (disconnectionResult.IsSuccess)
            {
                DomainEventPublisher.Publish(
                    new VoiceChatConnectionStateEvent(
                        voiceChat.Id,
                        oldClient.Id,
                        VoiceChatConnectionState.DISCONNECTED
                    )
                );
            }
        }

        Result connectionResult = voiceChat.Connect(client);
        if (connectionResult.IsFailure)
            return connectionResult;
        client.VoiceChatId = voiceChat.Id;

        DomainEventPublisher.Publish(
            new VoiceChatConnectionStateEvent(
                voiceChat.Id,
                client.Id,
                VoiceChatConnectionState.CONNECTED
            )
        );
        return Result.Success();
    }

    /// <summary>
    /// Отключение клиента пользователя от голосового канала
    /// </summary>
    /// <param name="voiceChat"></param>
    /// <param name="client"></param>
    /// <returns></returns>
    public Result Disconnect(IVoiceChat voiceChat, Client client)
    {
        ArgumentNullException.ThrowIfNull(voiceChat);
        ArgumentNullException.ThrowIfNull(client);
        Result disconnectResult = voiceChat.Disconnect(client);
        if (disconnectResult.IsFailure)
            return disconnectResult;
        client.VoiceChatId = null;

        DomainEventPublisher.Publish(
            new VoiceChatConnectionStateEvent(
                voiceChat.Id,
                client.Id,
                VoiceChatConnectionState.DISCONNECTED
            )
        );
        return Result.Success();
    }
}
