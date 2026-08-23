using System.Collections.ObjectModel;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.Channel;

namespace Domain.Services.ServerManagement;

/// <summary>
/// Контекст удаления сервера
/// </summary>
public sealed class DeleteServerContext
{
    /// <summary>
    /// Удаляемый сервер
    /// </summary>
    public Server Server { get; }

    /// <summary>
    /// Список голосовых каналов сервера
    /// </summary>
    public ReadOnlyCollection<VoiceChannel> VoiceChannels { get; }

    /// <summary>
    /// Список текстовых каналов сервера
    /// </summary>
    public ReadOnlyCollection<TextChannel> TextChannels { get; }

    /// <summary>
    /// Список активных голосовых клиентов в голосовых каналах сервера
    /// </summary>
    public ReadOnlyCollection<Client> ActiveClients { get; }

    /// <summary>
    /// Конструктор контекста
    /// </summary>
    /// <param name="server"><see cref="Server"/></param>
    /// <param name="voiceChannels"><see cref="VoiceChannels"/></param>
    /// <param name="textChannels"><see cref="TextChannels"/></param>
    /// <param name="activeClients"><see cref="ActiveClients"/></param>
    public DeleteServerContext(
        Server server,
        IEnumerable<VoiceChannel> voiceChannels,
        IEnumerable<TextChannel> textChannels,
        IEnumerable<Client> activeClients
    )
    {
        ArgumentNullException.ThrowIfNull(server);
        ArgumentNullException.ThrowIfNull(voiceChannels);
        ArgumentNullException.ThrowIfNull(textChannels);
        ArgumentNullException.ThrowIfNull(activeClients);
        List<VoiceChannel> voiceList = voiceChannels.ToList();
        List<TextChannel> textList = textChannels.ToList();
        List<Client> clientsList = activeClients.ToList();
        ValidateChannelsBelongToServer(server, voiceList, textList);
        ValidateNoDuplicateClientIdsInList(clientsList);
        Dictionary<ClientId, (UserId UserId, VoiceChannelId ChannelId)> fromVoice =
            BuildVoiceChannelClientIndex(voiceList);
        ValidateActiveClientsMatchVoiceState(fromVoice, clientsList);
        Server = server;
        VoiceChannels = new ReadOnlyCollection<VoiceChannel>(voiceList);
        TextChannels = new ReadOnlyCollection<TextChannel>(textList);
        ActiveClients = new ReadOnlyCollection<Client>(clientsList);
    }

    /// <summary>
    /// Валидация принадлежности списка каналов серверу
    /// </summary>
    /// <param name="server">сервер</param>
    /// <param name="voiceChannels">список голосовых каналов</param>
    /// <param name="textChannels">список текстовых каналов</param>
    /// <exception cref="ArgumentException">ошибки валидации</exception>
    private static void ValidateChannelsBelongToServer(
        Server server,
        List<VoiceChannel> voiceChannels,
        List<TextChannel> textChannels)
    {
        textChannels.Cast<Channel>().Concat(voiceChannels).ToList().ForEach(channel =>
        {
            if (!channel.ServerId.Equals(server.Id))
            {
                throw new ArgumentException($"Канал с id {channel.ChannelId.Value} принадлежит другому серверу.");
            }
        });
    }

    /// <summary>
    /// Валидация отсутствия клиентов с одинаковыми идентификаторами в списке клиентов.
    /// </summary>
    /// <param name="clients">список клиентов</param>
    /// <exception cref="ArgumentException">ошибки валидации</exception>
    private static void ValidateNoDuplicateClientIdsInList(List<Client> clients)
    {
        HashSet<ClientId> seen = [];
        foreach (Client c in clients)
        {
            if (!seen.Add(c.Id))
                throw new ArgumentException("Список клиентов содержит дубликат ClientId.");
        }
    }

    /// <summary>
    /// Построить список клиент-(пользователь-канал)
    /// </summary>
    /// <param name="voiceChannels"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    private static Dictionary<ClientId, (UserId UserId, VoiceChannelId ChannelId)> BuildVoiceChannelClientIndex(
        List<VoiceChannel> voiceChannels)
    {
        Dictionary<ClientId, (UserId UserId, VoiceChannelId ChannelId)> map = new();

        voiceChannels.ForEach(vc =>
        {
            vc.Clients.ToList().ForEach(vcc =>
            {
                if (!map.TryAdd(vcc.ClientId, (vcc.UserId, vc.Id)))
                {
                    throw new ArgumentException(
                        $"Клиент {vcc.ClientId.Value} встречается в голосовых каналах более одного раза.",
                        nameof(voiceChannels));
                }
            });
        });

        return map;
    }

    /// <summary>
    /// Валидация соответствия списка активных клиентов контекста и клиентов голосовых каналов сервера
    /// </summary>
    /// <param name="clientUserAndChannelDictionary">список клиент-(пользователь+канал)</param>
    /// <param name="activeClients">список активных клиентов</param>
    /// <exception cref="ArgumentException">ошибки валидации</exception>
    private static void ValidateActiveClientsMatchVoiceState(
        Dictionary<ClientId, (UserId UserId, VoiceChannelId ChannelId)> clientUserAndChannelDictionary,
        List<Client> activeClients)
    {
        if (clientUserAndChannelDictionary.Count != activeClients.Count)
        {
            throw new ArgumentException(
                $"Число активных клиентов ({activeClients.Count}) не совпадает с числом записей в голосовых каналах ({clientUserAndChannelDictionary.Count}).",
                nameof(activeClients));
        }

        Dictionary<ClientId, Client> byId = activeClients.ToDictionary(c => c.Id);
        foreach (KeyValuePair<ClientId, (UserId UserId, VoiceChannelId ChannelId)> kv in clientUserAndChannelDictionary)
        {
            ClientId clientId = kv.Key;
            (UserId expectedUserId, VoiceChannelId expectedChannelId) = kv.Value;
            if (!byId.TryGetValue(clientId, out Client? client))
            {
                throw new ArgumentException(
                    $"В голосовом канале указан клиент {clientId.Value}, которого нет в списке активных клиентов.",
                    nameof(activeClients));
            }

            if (!client.UserId.Equals(expectedUserId))
            {
                throw new ArgumentException(
                    $"Клиент {clientId.Value}: UserId в списке активных клиентов не совпадает с записью в голосовом канале.",
                    nameof(activeClients));
            }

            if (client.VoiceChatId is null)
            {
                throw new ArgumentException(
                    $"Клиент {clientId.Value}: VoiceChatId должен быть задан для активного голосового клиента.",
                    nameof(activeClients));
            }

            if (!client.VoiceChatId.Value.Equals(expectedChannelId.Value))
            {
                throw new ArgumentException(
                    $"Клиент {clientId.Value}: VoiceChatId не совпадает с голосовым каналом, в котором он числится.",
                    nameof(activeClients));
            }
        }
    }
}
