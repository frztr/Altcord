using Domain.Aggregates.Message;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.Channel;
using Domain.Events.TextChannel;
using Domain.Events.VoiceChannel;
using Domain.Repositories;
using Domain.Services.Chat;
using Domain.Services.ServerAuth;
using Domain.Utils;

namespace Domain.Services.ChannelManagement;

/// <summary>
/// Сервис управления каналами
/// </summary>
/// <param name="serverAuthService">сервис для авторизации пользователя на сервере</param>
/// <param name="chatService">сервис для управления чатами</param>
/// <param name="serverRepository">репозиторий для <see cref="Server"/></param>
/// <param name="textChannelRepository">репозиторий для <see cref="TextChannel"/></param>
/// <param name="voiceChannelRepository">репозиторий для <see cref="VoiceChannel"/></param>
public class ChannelManagementService(
    ServerAuthService serverAuthService,
    ChatService chatService,
    IServerRepository serverRepository,
    ITextChannelRepository textChannelRepository,
    IVoiceChannelRepository voiceChannelRepository,
    IDomainEventSink domainEventSink
)
{
    /// <summary>
    /// Авторизовать пользователя как модератора на сервере
    /// </summary>
    /// <param name="server">сервер</param>
    /// <param name="changer">пользователь</param>
    /// <returns>Результат авторизации в качестве модератора</returns>
    private Result ModeratorAuth(Server server, User changer)
    {
        var serverAuthResult = UserServerAuth(server, changer);
        if (serverAuthResult.IsFailure)
            return Result.Failure(serverAuthResult.Error);
        if (!serverAuthResult.Value.Contains(ServerPermission.MANAGING_CHANNELS))
            return Result.Failure("Пользователь не может управлять каналами на данном сервере.");
        return Result.Success();
    }

    /// <summary>
    /// Авторизация пользователя на сервере
    /// </summary>
    /// <param name="server">сервер</param>
    /// <param name="member">пользователь</param>
    /// <returns>список разрешений на сервере</returns>
    private Result<List<ServerPermission>> UserServerAuth(
        Server server,
        User member
    )
    {
        return serverAuthService.Authorize(server, member);
    }

    /// <summary>
    /// Добавление пользователя в канал
    /// </summary>
    /// <param name="changer">добавляющий пользователь</param>
    /// <param name="channel">канал</param>
    /// <param name="member">добавляемый пользователь</param>
    /// <returns>результат операции</returns>
    public Result AddMemberToChannel(
        User changer,
        Channel channel,
        User member
    )
    {
        ArgumentNullException.ThrowIfNull(channel);
        var server = serverRepository.GetById(channel.ServerId);
        var result = new List<Func<Result>>
        {
            () => ModeratorAuth(server, changer),
            () => UserServerAuth(server, member),
            () => channel.AddMember(member)
        }.GetResultOrFirstFailure();
        if (result.IsFailure)
            return result;
        return Result.Success();
    }

    /// <summary>
    /// Удалить пользователя из канала
    /// </summary>
    /// <param name="changer">удаляющий пользователь</param>
    /// <param name="channel">канал</param>
    /// <param name="member">удаляемый пользователь</param>
    /// <returns></returns>
    public Result RemoveMemberFromChannel(
        User changer,
        Channel channel,
        User member
    )
    {
        ArgumentNullException.ThrowIfNull(channel);
        var server = serverRepository.GetById(channel.ServerId);
        var result = new List<Func<Result>>
        {
            () => ModeratorAuth(server, changer),
            () => UserServerAuth(server, member),
            () => channel.RemoveMember(member)
        }.GetResultOrFirstFailure();
        if (result.IsFailure)
            return result;
        return Result.Success();
    }

    /// <summary>
    /// Удалить текстовый канал
    /// </summary>
    /// <param name="user">пользователь, удаляющий канал</param>
    /// <param name="channel">канал</param>
    /// <returns>результат удаления канала</returns>
    public Result DeleteTextChannel(User user, TextChannel channel)
    {
        ArgumentNullException.ThrowIfNull(channel);
        Server server = serverRepository.GetById(channel.ServerId);
        var authResult = new List<Func<Result>>
        {
            () => ModeratorAuth(server, user),
            () => server.DeleteTextChannel(channel)
        }.GetResultOrFirstFailure();
        if (authResult.IsFailure)
            return Result.Failure(authResult.Error);

        domainEventSink.Enqueue(new TextChannelDeletedEvent(
            channel.Id
        ));
        return Result.Success();
    }

    /// <summary>
    /// Удалить голосовой канал
    /// </summary>
    /// <param name="user">пользователь удаляющий канал</param>
    /// <param name="channel">канал</param>
    /// <returns>результат операции</returns>
    public Result DeleteVoiceChannel(User user, VoiceChannel channel)
    {
        ArgumentNullException.ThrowIfNull(channel);
        Server server = serverRepository.GetById(channel.ServerId);
        var result = new List<Func<Result>>
        {
            () => ModeratorAuth(server, user),
            () => server.DeleteVoiceChannel(channel)
        }.GetResultOrFirstFailure();

        if (result.IsFailure)
            return Result.Failure(result.Error);

        domainEventSink.Enqueue(new VoiceChannelDeletedEvent(
            channel.Id
        ));

        return Result.Success();
    }

    /// <summary>
    /// Создать текстовый канал
    /// </summary>
    /// <param name="user">пользователь, создающий канал</param>
    /// <param name="server">сервер</param>
    /// <param name="name">название текстового канала</param>
    /// <param name="isPrivate">флаг частного канала</param>
    /// <returns>текстовый канал</returns>
    public Result<TextChannel> CreateTextChannel(
        User user,
        Server server,
        string name,
        bool isPrivate = false
    )
    {
        ArgumentNullException.ThrowIfNull(server);
        var moderatorAuthResult = ModeratorAuth(server, user);
        if (moderatorAuthResult.IsFailure)
            return Result<TextChannel>.Failure(moderatorAuthResult.Error);
        return server
            .CreateTextChannel(
                textChannelRepository.GetNextId(),
                name,
                isPrivate
            );
    }

    /// <summary>
    /// Создать голосовой канал
    /// </summary>
    /// <param name="user">пользователь, создающий канал</param>
    /// <param name="server">сервер</param>
    /// <param name="name">название канала</param>
    /// <param name="isPrivate">флаг частного канала</param>
    /// <returns>голосовой канал</returns>
    public Result<VoiceChannel> CreateVoiceChannel(
        User user,
        Server server,
        string name,
        bool isPrivate = false
    )
    {
        ArgumentNullException.ThrowIfNull(server);
        var moderatorAuthResult = ModeratorAuth(server, user);
        if (moderatorAuthResult.IsFailure)
            return Result<VoiceChannel>.Failure(moderatorAuthResult.Error);
        return server
            .CreateVoiceChannel(
                voiceChannelRepository.GetNextId(),
                name,
                isPrivate
            );
    }

    /// <summary>
    /// Отправить сообщение.
    /// Если сообщение слишком большое или список вложений содержит много элементов, сообщение отправляется не одно, а несколько.
    /// </summary>
    /// <param name="from">отправитель сообщения</param>
    /// <param name="channel">канал</param>
    /// <param name="text">текст сообщения</param>
    /// <param name="attachments">список вложений</param>
    /// <returns>результат отправки сообщений</returns>
    public Result<List<IResult<Message>>> SendMessage(User from, Channel channel, string text = "",
        List<MessageAttachment>? attachments = null)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(channel);
        var server = serverRepository.GetById(channel.ServerId);
        UserServerAuth(server, from);
        return chatService.AddMessagesToChat(from.Id, channel, text, attachments);
    }
}
