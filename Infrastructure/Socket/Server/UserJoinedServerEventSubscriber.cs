using System.Threading.Channels;
using ApplicationLayer.DTO;
using ApplicationLayer.Socket.Server.BroadcastJob;
using Domain;
using Domain.Aggregates.User;
using Domain.Events.User;
using Domain.Repositories;

namespace Infrastructure.Socket.Server;

public sealed class UserJoinedServerEventSubscriber(
    IUserRepository userRepository,
    Channel<ServerBroadcastJob> broadcastChannel
) : ISubscriber<UserJoinedServerEvent>
{
    public async Task Handle(UserJoinedServerEvent @event)
    {
        User? user = userRepository.FindById(@event.UserId);
        if (user is null)
            return;
        await broadcastChannel.Writer.WriteAsync(
            new UserJoinedServerBroadcastJob(
                @event.ServerId,
                new SimpleUserDto(user.Id.Value, user.Name)),
            CancellationToken.None);
    }
}