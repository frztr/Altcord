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

namespace ApplicationLayer.Voice.Disconnect;

public sealed class DisconnectVoiceCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IClientRepository clientRepository,
    IVoiceChatRepository voiceChatRepository,
    VoiceConnectionService voiceConnectionService,
    ICallRepository callRepository,
    IRoomRepository roomRepository,
    IVoiceChannelRepository voiceChannelRepository,
    IServerRepository serverRepository,
    IVoiceParticipantControlService voiceParticipantControlService
) : IRequestHandler<DisconnectVoiceCommand, Result>
{
    public async Task<Result> Handle(DisconnectVoiceCommand request, CancellationToken cancellationToken)
    {
        User user = userRepository.GetById(currentUser.GetRequiredUserId());
        Client client = clientRepository.GetById(new ClientId(request.ClientId));
        if (!client.UserId.Equals(user.Id))
            return Result.Failure("Клиент не принадлежит пользователю.");
        if (client.VoiceChatId is null)
            return Result.Failure("Клиент не подключен к голосовому чату.");
        IVoiceChat? chat = voiceChatRepository.FindById(client.VoiceChatId);
        if (chat is null)
            return Result.Failure("Не удалось восстановить текущее голосовое подключение клиента.");
        Result<IVoiceConnection> currentConnectionResult = BuildCurrentConnection(chat, client);
        if (currentConnectionResult.IsFailure)
            return Result.Failure(currentConnectionResult.Error);
        IVoiceConnection currentConnection = currentConnectionResult.Value;
        Result disconnectResult = voiceConnectionService.Disconnect(
            new VoiceDisconnectionContext(currentConnection, client));
        if (disconnectResult.IsFailure)
            return (Result.Failure(disconnectResult.Error));
        PersistAfterDisconnect(currentConnection, client);

        string identity = user.Id.Value.ToString("N");
        Result lkResult = await voiceParticipantControlService.RemoveParticipant(chat.Id, identity, cancellationToken);
        if (lkResult.IsFailure)
            return Result.Failure(lkResult.Error);

        return Result.Success();
    }

    private Result<IVoiceConnection> BuildCurrentConnection(IVoiceChat chat, Client client)
    {
        switch (chat)
        {
            case Call call:
            {
                IRoom room = roomRepository.GetById(call.RoomId);
                Client? lastClient = null;
                if (chat.Clients.Count == 2)
                {
                    ClientId? anotherClientId = chat.Clients
                        .Where(x => !x.ClientId.Equals(client.Id))
                        .Select(x => x.ClientId)
                        .FirstOrDefault();
                    if (anotherClientId is not null)
                        lastClient = clientRepository.GetById(anotherClientId);
                }

                return Result<IVoiceConnection>.Success(
                    new RoomVoiceConnection(room, call, lastClient));
            }
            case VoiceChannel channel:
            {
                Domain.Aggregates.Server.Server server = serverRepository.GetById(channel.ServerId);
                return Result<IVoiceConnection>.Success(new VoiceChannelVoiceConnection(server, channel));
            }
            default:
                return Result<IVoiceConnection>.Failure("Неподдерживаемый тип голосового чата.");
        }
    }

    private void PersistAfterDisconnect(IVoiceConnection currentConnection, Client client)
    {
        if (currentConnection is RoomVoiceConnection roomVoiceConnection &&
            currentConnection.VoiceChat is Call call)
        {
            callRepository.Save(call);
            roomRepository.Save(roomVoiceConnection.Room);
            if (currentConnection is RoomVoiceConnection roomConnection &&
                roomConnection.LastClient != null)
            {
                clientRepository.Save(roomConnection.LastClient);
            }
        }
        else if (currentConnection.VoiceChat is VoiceChannel channel)
        {
            voiceChannelRepository.Save(channel);
        }

        clientRepository.Save(client);
    }
}