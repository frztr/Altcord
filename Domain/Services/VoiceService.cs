using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.VoiceChannelAggregate;
using Domain.Aggregates.VoiceChatAggregate;
using Domain.Events;
using Domain.Repositories;

namespace Domain.Services;

public class VoiceService(
    IClientRepository clientRepository,
    IVoiceChatRepository voiceChatRepository,
    IUserRepository userRepository
)
{
    public void connect(VoiceChat voiceChat, Client client)
    {
        if (client.VoiceChatId != null && voiceChat.Id != client.VoiceChatId)
        {
            var oldChat = voiceChatRepository.getById(client.VoiceChatId);
            disconnect(oldChat, client);
            voiceChatRepository.Save(oldChat);
        }
        var oldMember = voiceChat.Members.FirstOrDefault(x => x != null && x.UserId.Equals(client.UserId));
        if (oldMember != null)
        {
            var oldClient = clientRepository.getById(oldMember.ClientId);
            disconnect(voiceChat, oldClient);
            clientRepository.Save(oldClient);
        }

        voiceChat.Connect(client);
        client.VoiceChatId = voiceChat.Id;

        voiceChatRepository.Save(voiceChat);
        clientRepository.Save(client);

        DomainEventPublisher.Run(
            new VoiceChatConnectionStateEvent(
                voiceChat.Id,
                client.Id,
                VoiceChatConnectionStateEventType.CONNECTED
            )
        );
    }

    public void disconnect(VoiceChat voiceChat, Client client)
    {
        voiceChat.Disconnect(client);
        client.VoiceChatId = null;

        DomainEventPublisher.Run(
            new VoiceChatConnectionStateEvent(
                voiceChat.Id,
                client.Id,
                VoiceChatConnectionStateEventType.DISCONNECTED
            )
        );
    }

    public void Сonnect(VoiceChannel voiceChannel, Client client)
    {
        var user = userRepository.getById(client.UserId);
        if (!user.Servers.Contains(voiceChannel.ServerId))
            throw new Exception("Пользователь не находится на данном сервере.");
        voiceChannel.Connect(client);
    }

    public void Disconnect(VoiceChannel voiceChannel, Client client)
    {
        voiceChannel.Disconnect(client);
    }
}