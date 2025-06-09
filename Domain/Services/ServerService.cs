using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.InviteLinkAggregate;
using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.TextChannelAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Aggregates.VoiceChannelAggregate;
using Domain.Aggregates.VoiceChatAggregate;
using Domain.Events;
using Domain.Factories;
using Domain.Repositories;

namespace Domain.Services;

public class ServerService(
    IServerRepository serverRepository,
    IServerMembershipService serverMembershipService,
    ITextChannelRepository textChannelRepository,
    IChatRepository chatRepository,
    IVoiceChatRepository voiceChatRepository,
    IVoiceChannelRepository voiceChannelRepository
)
{
    public void JoinByLink(
        InviteLink link,
        User user
    )
    {
        if (link.Expired.HasValue && DateTime.Now > link.Expired)
            throw new Exception("Приглашение истекло.");
        if (serverMembershipService.getMemberCount(link.ServerId) + 1 > 200000)
            throw new Exception("Сервер не может иметь более 200000 участников.");
        var server = serverRepository.getById(link.ServerId);
        user.JoinServer(server);
        DomainEventPublisher.Run(
            new UserJoinedServerEvent(
                user.Id,
                server.Id
            )
        );
    }

    public void CreateServer(User user, string name)
    {
        var servers = serverRepository.getByIds(user.Servers).Where(x => x.Host == user.Id);
        if (servers.Count() + 1 > 20)
            throw new Exception("Пользователь не может создать более 20 серверов.");
        Server server = new Server(
            serverRepository.getNextId(),
            user.Id,
            name);
        user.JoinServer(server);
        serverRepository.Add(server);
        DomainEventPublisher.Run(
            new UserJoinedServerEvent(
                user.Id,
                server.Id
            )
        );
    }

    public void DeleteServer(User user, Server server)
    {
        if (server.Host != user.Id)
            throw new Exception("Сервер может удалить только владелец сервера.");
        DomainEventPublisher.Run(new ServerDeletedEvent(server.Id));
    }

    public void DeleteTextChannel(User user, Server server, TextChannel channel)
    {
        if (!server.TextChannels.Contains(channel.Id))
            throw new Exception("Текстовый канал на сервере не найден.");
        if (server.Host != user.Id)
            throw new Exception("Данный пользователь не может удалять текстовые каналы на сервере.");

        var chat = chatRepository.GetById(channel.ChatId);

        chatRepository.Delete(chat);
        chat.Destroy();
        DomainEventPublisher.Run(new TextChannelDeletedEvent(
            channel.Id
        ));
    }

    public void DeleteVoiceChannel(User user, Server server, VoiceChannel channel)
    {
        if (!server.VoiceChannels.Contains(channel.Id))
            throw new Exception("Голосовой канал на сервере не найден.");
        if (server.Host != user.Id)
            throw new Exception("Данный пользователь не может удалять текстовые каналы на сервере.");

        var chat = chatRepository.GetById(channel.ChatId);

        chatRepository.Delete(chat);
        chat.Destroy();
        DomainEventPublisher.Run(new VoiceChannelDeletedEvent(
            channel.Id
        ));
    }

    public TextChannel CreateTextChannel(User user,Server server, string name)
    {
        if (server.Host != user.Id)
            throw new Exception("Данный пользователь не может создать текстовый канал на сервере");
        if (server.TextChannels.Count + 1 > 100)
            throw new Exception("На сервере не может быть более 100 текстовых каналов");

        Chat chat = new Chat(
            chatRepository.getNextId()
        );

        TextChannel textChannel = new TextChannel(
        textChannelRepository.getNextId(),
        name,
        chat.Id
        );

        server.TextChannels.Add(textChannel.Id);

        chatRepository.Add(chat);
        textChannelRepository.Add(textChannel);
        serverRepository.Add(server);

        return textChannel;
    }

    public VoiceChannel CreateVoiceChannel(User user,Server server, string name)
    {
        if (server.Host != user.Id)
            throw new Exception("Данный пользователь не может создать голосовой канал на сервере");
        if (server.VoiceChannels.Count + 1 > 100)
            throw new Exception("В сервере не может быть более 100 голосовых каналов");

        VoiceChat voiceChat = new VoiceChat(
            voiceChatRepository.getNextId()
        );

        Chat chat = new Chat(
            chatRepository.getNextId()
        );

        VoiceChannel voiceChannel = new VoiceChannel(
        voiceChannelRepository.getNextId(),
        name,
        chat.Id,
        voiceChat.Id,
        server.Id
        );


        server.VoiceChannels.Add(voiceChannel.Id);

        chatRepository.Add(chat);
        voiceChatRepository.Add(voiceChat);
        voiceChannelRepository.Add(voiceChannel);
        serverRepository.Add(server);
        
        return voiceChannel;
    }
}