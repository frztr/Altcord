using ApplicationLayer.Auth;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Domain.Repositories;
using Domain.Services.VoiceConnection;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Voice.Connect;

public sealed class ConnectVoiceCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IClientRepository clientRepository,
    IVoiceChatRepository voiceChatRepository,
    VoiceConnectionService voiceConnectionService,
    IVoiceTokenService voiceTokenService,
    IVoiceConnectionOptions voiceConnectionOptions,
    ICallRepository callRepository,
    IRoomRepository roomRepository,
    IVoiceChannelRepository voiceChannelRepository,
    IServerRepository serverRepository
) : IRequestHandler<ConnectVoiceCommand, Result<ConnectVoiceResponse>>
{
    public Task<Result<ConnectVoiceResponse>> Handle(ConnectVoiceCommand request,
        CancellationToken cancellationToken)
    {
        Client? previousClient = null;
        User user = userRepository.GetById(currentUser.GetRequiredUserId());
        Client client = clientRepository.GetById(new ClientId(request.ClientId));
        if (!client.UserId.Equals(user.Id))
            return Task.FromResult(Result<ConnectVoiceResponse>.Failure("Клиент не принадлежит пользователю."));

        IVoiceConnection? previousConnection = null;
        if (client.VoiceChatId is not null)
        {
            IVoiceChat? prevChat = voiceChatRepository.FindByGuid(client.VoiceChatId.Value);
            if (prevChat is null)
            {
                return Task.FromResult(Result<ConnectVoiceResponse>.Failure(
                    "Не удалось восстановить текущее голосовое подключение клиента."));
            }

            Result<IVoiceConnection> previousConnectionCreateResult = ResolvePreviousConnection(prevChat, user);
            if (previousConnectionCreateResult.IsFailure)
                return Task.FromResult(Result<ConnectVoiceResponse>.Failure(previousConnectionCreateResult.Error));
            previousConnection = previousConnectionCreateResult.Value;
        }

        IRoom? targetRoom = roomRepository.FindRoomByGuid(request.VoiceChatId);
        IVoiceChat? targetChat = null;
        IVoiceConnection targetConnection;

        if (targetRoom is not null)
        {
            if (targetRoom.ActiveCallId is not null)
            {
                targetChat = callRepository.GetById(targetRoom.ActiveCallId);
                targetConnection = new RoomVoiceConnection(targetRoom, targetChat as Call, null);
            }
            else
            {
                targetConnection = new RoomVoiceConnection(targetRoom, null, null);
            }
        }
        else
        {
            targetChat = voiceChatRepository.FindByGuid(request.VoiceChatId);

            switch (targetChat)
            {
                case VoiceChannel voiceChannel:
                    Domain.Aggregates.Server.Server server = serverRepository.GetById(voiceChannel.ServerId);
                    targetConnection = new VoiceChannelVoiceConnection(server, voiceChannel);
                    break;
                case Call call:
                    IRoom room = roomRepository.GetById(call.RoomId);
                    targetConnection = new RoomVoiceConnection(room, call, null);
                    break;
                default:
                    return Task.FromResult(Result<ConnectVoiceResponse>.Failure("Голосовой чат не найден."));
            }
        }

        if (targetChat is not null)
        {
            if (client.VoiceChatId is not null &&
                client.VoiceChatId.Value == targetChat.Id.Value)
                return Task.FromResult(Result<ConnectVoiceResponse>.Success(BuildLiveKitResponse(user, targetChat)));

            VoiceChatClient? previousChatClient = targetChat.Clients.FirstOrDefault(c =>
                c.UserId.Equals(user.Id) && !c.ClientId.Equals(client.Id));
            if (previousChatClient is not null)
            {
                previousClient = clientRepository.GetById(previousChatClient.ClientId);
            }
        }

        var ctx = new VoiceConnectionContext(client, targetConnection, previousConnection, previousClient);
        Result connectResult = voiceConnectionService.Connect(ctx);
        if (connectResult.IsFailure)
            return Task.FromResult(Result<ConnectVoiceResponse>.Failure(connectResult.Error));

        PersistAfterConnect(ctx, previousConnection);

        IVoiceChat effectiveChat = ctx.TargetConnection.VoiceChat
                                   ?? targetChat
                                   ?? throw new InvalidOperationException("Voice chat was not resolved after connect.");
        return Task.FromResult(Result<ConnectVoiceResponse>.Success(BuildLiveKitResponse(user, effectiveChat)));
    }

    private ConnectVoiceResponse BuildLiveKitResponse(User user, IVoiceChat chat)
    {
        string url = voiceConnectionOptions.PublicUrl;
        string identity = user.Id.Value.ToString("N");
        string token = voiceTokenService.CreateJoinToken(identity, user.Name, chat.Id);
        return new ConnectVoiceResponse(url, token, chat.Id.Value);
    }

    private void PersistAfterConnect(VoiceConnectionContext ctx, IVoiceConnection? previousConnection)
    {
        if (previousConnection != null)
            PersistVoiceConnection(previousConnection);

        PersistVoiceConnection(ctx.TargetConnection);

        clientRepository.Save(ctx.Client);
        if (ctx.PreviousClient is not null)
            clientRepository.Save(ctx.PreviousClient);
    }

    private void PersistVoiceConnection(IVoiceConnection connection)
    {
        if (connection is RoomVoiceConnection roomVoiceConnection &&
            roomVoiceConnection.ActiveCall is not null)
        {
            if (callRepository.FindById(roomVoiceConnection.ActiveCall.Id) is null)
                callRepository.Add(roomVoiceConnection.ActiveCall);
            else
                callRepository.Save(roomVoiceConnection.ActiveCall);

            if (roomVoiceConnection.LastClient != null)
                clientRepository.Save(roomVoiceConnection.LastClient);

            roomRepository.Save(roomVoiceConnection.Room);
        }
        else if (connection.VoiceChat is VoiceChannel channel)
        {
            voiceChannelRepository.Save(channel);
        }
    }

    private Result<IVoiceConnection> ResolvePreviousConnection(IVoiceChat chat, User user)
    {
        return chat switch
        {
            Call call =>
                Result<IVoiceConnection>.Success(
                    new RoomVoiceConnection(
                        roomRepository.GetById(call.RoomId),
                        call,
                        ((IVoiceChat)call).Clients.Count == 2
                            ? clientRepository.GetById(((IVoiceChat)call).Clients
                                .First(x => !Equals(x.UserId, user.Id)).ClientId)
                            : null)),
            VoiceChannel channel =>
                Result<IVoiceConnection>.Success(
                    new VoiceChannelVoiceConnection(serverRepository.GetById(channel.ServerId), channel)),
            _ => Result<IVoiceConnection>.Failure("Неподдерживаемый тип голосового чата.")
        };
    }
}