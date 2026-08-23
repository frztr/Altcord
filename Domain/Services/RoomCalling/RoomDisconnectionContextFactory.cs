using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Entities.VoiceChat;
using Domain.Repositories;
using Domain.Utils;

namespace Domain.Services.RoomCalling;

/// <summary>
/// Фабрика создания контекста отключения от комнаты
/// </summary>
/// <param name="callRepository"><see cref="ICallRepository"/></param>
/// <param name="clientRepository"><see cref="IClientRepository"/></param>
public class RoomDisconnectionContextFactory(
    ICallRepository callRepository,
    IClientRepository clientRepository
)
{
    private const string ClientNotFound = $"Не найден клиент данного пользователя в текущем звонке комнаты";

    /// <summary>
    /// Создание контекста
    /// </summary>
    /// <param name="room">комната, от которой выполняется отключение</param>
    /// <param name="user">пользователь, отключающийся от комнаты</param>
    /// <returns>результат создания контекста</returns>
    /// <exception cref="InvalidOperationException">ошибка при определении оставшегося пользователя звонка</exception>
    public Result<RoomDisconnectionContext> Create(
        IRoom room,
        User user)
    {
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(user);

        if (room.ActiveCallId == null)
            return Result<RoomDisconnectionContext>.Failure("У группы нет активного звонка");

        Call call = callRepository.GetById(room.ActiveCallId);
        IVoiceChat voiceChat = call;

        ClientId? userClientId = voiceChat.Clients.FirstOrDefault(vcc => Equals(vcc.UserId, user.Id))?.ClientId;

        if (userClientId is null)
            return Result<RoomDisconnectionContext>.Failure(ClientNotFound);

        Client? client = clientRepository.GetById(userClientId);

        Client? lastClient = null;

        if (voiceChat.Clients.Count == 2)
        {
            ClientId? lastClientId = voiceChat.Clients
                .Where(x => !Equals(x.ClientId, client.Id))
                .Select(x => (ClientId?)x.ClientId)
                .FirstOrDefault();
            if (lastClientId is null)
                throw new InvalidOperationException("Не удалось определить оставшегося клиента в звонке.");
            lastClient = clientRepository.GetById(lastClientId);
        }

        return Result<RoomDisconnectionContext>.Success(new RoomDisconnectionContext(
            room,
            call,
            client,
            lastClient));
    }
}
