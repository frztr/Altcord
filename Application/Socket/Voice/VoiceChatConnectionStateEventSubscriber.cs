using System.Threading.Channels;
using ApplicationLayer.Chat.Services;
using ApplicationLayer.DTO;
using Domain;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Client;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Domain.Events.VoiceChannel;
using Domain.Repositories;

namespace ApplicationLayer.Socket.Voice;

public sealed class VoiceChatConnectionStateEventSubscriber(
    IVoiceChatRepository voiceChatRepository,
    IRoomRepository roomRepository,
    IClientRepository clientRepository,
    IRecipientsResolver recipientsResolver,
    IUserRepository userRepository,
    Channel<VoiceChatConnectionStateNotification> voiceChatConnectionStateNotificationChannel
) : ISubscriber<VoiceChatConnectionStateEvent>
{
    public async Task Handle(VoiceChatConnectionStateEvent @event)
    {
        IVoiceChat? voiceChat = voiceChatRepository.FindById(@event.VoiceChatId);
        if (voiceChat is null)
            return;
        Client? actorClient = clientRepository.FindById(@event.ClientId);
        if (actorClient is null)
            return;
        User? actorUser = userRepository.FindById(actorClient.UserId);
        if (actorUser is null)
            return;
        SimpleUserDto actorDto = new(actorUser.Id.Value, actorUser.Name);
        IChat chat;
        switch (voiceChat)
        {
            case Call call:
                chat = roomRepository.GetById(call.RoomId);
                break;
            case VoiceChannel voiceChannel:
                chat = voiceChannel;
                break;
            default:
                return;
        }
        string hubMethod = GetEventName(@event.ConnectionState);
        var payload = new VoiceChatConnectionStateSocketDto(
            VoiceChatId: @event.VoiceChatId.Value,
            ClientId: @event.ClientId.Value,
            User: actorDto,
            State: @event.ConnectionState.ToString());
        await foreach (IReadOnlyList<UserId> batch in recipientsResolver.EnumerateRecipientBatchesAsync(chat, CancellationToken.None))
        {
            if (batch.Count == 0)
                continue;
            await voiceChatConnectionStateNotificationChannel.Writer.WriteAsync(
                new VoiceChatConnectionStateNotification(
                    RecipientUserIds: batch,
                    HubMethod: hubMethod,
                    Payload: payload),
                CancellationToken.None);
        }
    }
    private static string GetEventName(VoiceChatConnectionState state) =>
        state switch
        {
            VoiceChatConnectionState.CONNECTED => "voice.member.connected",
            VoiceChatConnectionState.DISCONNECTED => "voice.member.disconnected",
            _ => "voice.member.state"
        };
}
