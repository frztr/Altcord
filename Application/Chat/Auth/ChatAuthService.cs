using Domain.Aggregates.Chat;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Entities.Channel;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Utils;

namespace ApplicationLayer.Chat.Auth;

public class ChatAuthService(
    IUserRepository userRepository,
    IServerRepository serverRepository,
    ChannelAuthService channelAuthService) : IChatAuthService
{
    public Task<Result> Authorize(IChat chat, UserId actorId, CancellationToken ct)
    {
        User actor = userRepository.GetById(actorId);
        Result auth = chat switch
        {
            Channel channel => AuthorizeChannel(channel, actor),
            IRoom room => AuthorizeRoom(room, actor),
            _ => Result.Failure($"Неподдерживаемый тип чата: {chat.GetType().Name}.")
        };
        if (auth.IsFailure)
            return Task.FromResult(Result.Failure(auth.Error));
        return Task.FromResult(Result.Success());
    }

    private Result AuthorizeChannel(Channel channel, User actor)
    {
        Domain.Aggregates.Server.Server server = serverRepository.GetById(channel.ServerId);
        Result<List<ChannelPermission>> auth = channelAuthService.Authorize(
            new ChannelAuthContext(actor, server, channel));
        if (auth.IsFailure)
            return Result.Failure(auth.Error);
        return Result.Success();
    }

    private static Result AuthorizeRoom(IRoom room, User actor)
    {
        if (!room.HasMember(actor))
            return Result.Failure("Пользователь не состоит в данном чате.");
        return Result.Success();
    }

}