using System.Collections.ObjectModel;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;

namespace Domain.Services.ChannelManagement;

/// <summary>
/// Контекст удаления голосового канала
/// </summary>
public sealed class DeleteVoiceChannelContext
{
    /// <summary>
    /// Сервер, в котором выполняется удаление канала
    /// </summary>
    public Server Server { get; }

    /// <summary>
    /// Удаляемый канал
    /// </summary>
    public VoiceChannel Channel { get; }

    /// <summary>
    /// Пользователь, выполняющий удаление
    /// </summary>
    public User ActingUser { get; }

    /// <summary>
    /// Список активных клиентов голосового канала
    /// </summary>
    public ReadOnlyCollection<Client> ActiveClients { get; }

    /// <summary>
    /// Конструктор удаления голосового канала
    /// </summary>
    /// <param name="server"><see cref="Server"/></param>
    /// <param name="channel"><see cref="Channel"/></param>
    /// <param name="actingUser"><see cref="ActingUser"/></param>
    /// <param name="activeClients"><see cref="ActiveClients"/></param>
    /// <exception cref="ArgumentException">ошибки при предоставлении аргументов при создании контекста</exception>
    public DeleteVoiceChannelContext(
        Server server,
        VoiceChannel channel,
        User actingUser,
        IEnumerable<Client> activeClients)
    {
        ArgumentNullException.ThrowIfNull(server);
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(actingUser);
        ArgumentNullException.ThrowIfNull(activeClients);
        if (!channel.ServerId.Equals(server.Id))
            throw new ArgumentException($"Канал с id {channel.ChannelId.Value} принадлежит другому серверу.");
        if (!server.VoiceChannels.Contains(channel.Id))
            throw new ArgumentException(
                $"Голосовой канал {channel.ChannelId.Value} не входит в список каналов сервера.");
        List<Client> clientsList = activeClients.ToList();
        ValidateNoDuplicateClientIds(clientsList);
        ValidateVoiceClientsMatchChannel(channel, clientsList);
        Server = server;
        Channel = channel;
        ActingUser = actingUser;
        ActiveClients = new ReadOnlyCollection<Client>(clientsList);
    }

    /// <summary>
    /// Провалидировать список клиентов на отсутствие дубликатов
    /// </summary>
    /// <param name="clients">список клиентов</param>
    /// <exception cref="ArgumentException">ошибка возникает при наличии двух client с одинаковыми ClientId в списке.</exception>
    private static void ValidateNoDuplicateClientIds(List<Client> clients)
    {
        HashSet<ClientId> seen = [];
        foreach (Client c in clients)
        {
            if (!seen.Add(c.Id))
                throw new ArgumentException("Список клиентов содержит дубликат ClientId.", nameof(clients));
        }
    }

    /// <summary>
    /// Провалидировать совпадение списка активных клиентов контекста и активных клиентов голосового чата самого канала
    /// </summary>
    /// <param name="channel">голосовой канал</param>
    /// <param name="activeClients">список активных клиентов</param>
    /// <exception cref="ArgumentException">ошибка при предоставлении аргументов</exception>
    private static void ValidateVoiceClientsMatchChannel(VoiceChannel channel, List<Client> activeClients)
    {
        ReadOnlyCollection<VoiceChatClient> room = channel.Clients;
        if (room.Count != activeClients.Count)
        {
            throw new ArgumentException(
                $"Число активных клиентов ({activeClients.Count}) не совпадает с числом в голосовом канале ({room.Count}).");
        }

        Dictionary<ClientId, Client> byId = activeClients.ToDictionary(c => c.Id);
        room.ToList().ForEach(vcc =>
        {
            if (!byId.TryGetValue(vcc.ClientId, out Client? client))
            {
                throw new ArgumentException(
                    $"В голосовом канале указан клиент {vcc.ClientId.Value}, которого нет в списке активных клиентов.");
            }

            if (!client.UserId.Equals(vcc.UserId))
            {
                throw new ArgumentException(
                    $"Клиент {vcc.ClientId.Value}: UserId не совпадает с записью в голосовом канале.");
            }

            if (client.VoiceChatId is null)
            {
                throw new ArgumentException(
                    $"Клиент {vcc.ClientId.Value}: VoiceChatId должен быть задан.");
            }

            if (!client.VoiceChatId.Value.Equals(channel.Id.Value))
            {
                throw new ArgumentException(
                    $"Клиент {vcc.ClientId.Value}: VoiceChatId не совпадает с удаляемым каналом.");
            }
        });
    }
}
