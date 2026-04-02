using Domain;
using Domain.Events;
using Domain.Events.Chat;
using Domain.Events.Message;
using Domain.Events.Server;
using Domain.Events.TextChannel;
using Domain.Events.User;
using Domain.Events.VoiceChannel;
using Microsoft.Extensions.DependencyInjection;

namespace ApplicationLayer.DomainEvents;

public sealed class DomainEventSubscriberDispatcher(IServiceProvider services)
{
    public void DispatchAll(IReadOnlyList<IDomainEvent> events)
    {
        foreach (IDomainEvent e in events)
            Dispatch(e);
    }
    private void Dispatch(IDomainEvent e)
    {
        switch (e)
        {
            case FriendRequestStatusChanged ev:
                InvokeHandlers(ev);
                break;
            case UserLeftServerEvent ev:
                InvokeHandlers(ev);
                break;
            case UserJoinedServerEvent ev:
                InvokeHandlers(ev);
                break;
            case ServerDeletedEvent ev:
                InvokeHandlers(ev);
                break;
            case MessageDeletedEvent ev:
                InvokeHandlers(ev);
                break;
            case MessageSentEvent ev:
                InvokeHandlers(ev);
                break;
            case ChatMessageSentEvent ev:
                InvokeHandlers(ev);
                break;
            case ChatDestroyEvent ev:
                InvokeHandlers(ev);
                break;
            case TextChannelDeletedEvent ev:
                InvokeHandlers(ev);
                break;
            case VoiceChannelDeletedEvent ev:
                InvokeHandlers(ev);
                break;
            case VoiceChatConnectionStateEvent ev:
                InvokeHandlers(ev);
                break;
            case VoiceChannelUserConnectedEvent ev:
                InvokeHandlers(ev);
                break;
            case VoiceChannelUserDisconnectedEvent ev:
                InvokeHandlers(ev);
                break;
            default:
                throw new InvalidOperationException(
                    $"No dispatch branch for domain event type {e.GetType().FullName}.");
        }
    }
    private void InvokeHandlers<T>(T @event) where T : IDomainEvent
    {
        foreach (ISubscriber<T> subscriber in services.GetServices<ISubscriber<T>>())
            subscriber.Handle(@event);
    }
}