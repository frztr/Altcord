using Domain;
using Domain.Events;
using Domain.Events.Chat;
using Domain.Events.Group;
using Domain.Events.Message;
using Domain.Events.Server;
using Domain.Events.TextChannel;
using Domain.Events.User;
using Domain.Events.VoiceChannel;
using Microsoft.Extensions.DependencyInjection;

namespace ApplicationLayer.DomainEvents;

public sealed class DomainEventSubscriberDispatcher(IServiceProvider services)
{
    public async Task DispatchAll(IReadOnlyList<IDomainEvent> events)
    {
        foreach (IDomainEvent e in events)
            await Dispatch(e);
    }

    private async Task Dispatch(IDomainEvent e)
    {
        switch (e)
        {
            case FriendRequestStatusChanged ev:
                await InvokeHandlers(ev);
                break;
            case UserLeftServerEvent ev:
                await InvokeHandlers(ev);
                break;
            case UserJoinedServerEvent ev:
                await InvokeHandlers(ev);
                break;
            case ServerDeletedEvent ev:
                await InvokeHandlers(ev);
                break;
            case MessageDeletedEvent ev:
                await InvokeHandlers(ev);
                break;
            case MessageSentEvent ev:
                await InvokeHandlers(ev);
                break;
            case ChatMessageSentEvent ev:
                await InvokeHandlers(ev);
                break;
            case ChatDestroyEvent ev:
                await InvokeHandlers(ev);
                break;
            case ChannelDeletedEvent ev:
                await InvokeHandlers(ev);
                break;
            case VoiceChatConnectionStateEvent ev:
                await InvokeHandlers(ev);
                break;
            case VoiceChannelUserConnectedEvent ev:
                await InvokeHandlers(ev);
                break;
            case VoiceChannelUserDisconnectedEvent ev:
                await InvokeHandlers(ev);
                break;
            case ChannelCreatedEvent ev:
                await InvokeHandlers(ev);
                break;
            case GroupCreatedEvent ev:
                await InvokeHandlers(ev);
                break;
            case GroupMemberLeftEvent ev:
                await InvokeHandlers(ev);
                break;
            case GroupMemberAddedEvent ev:
                await InvokeHandlers(ev);
                break;
            default:
                throw new InvalidOperationException(
                    $"No dispatch branch for domain event type {e.GetType().FullName}.");
        }
    }

    private async Task InvokeHandlers<T>(T @event) where T : IDomainEvent
    {
        IEnumerable<ISubscriber<T>> subscribers = services.GetServices<ISubscriber<T>>();
        await Task.WhenAll(subscribers.Select(s => s.Handle(@event)));
    }
}