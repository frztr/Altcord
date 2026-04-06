using System.Collections.ObjectModel;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.Channel;

namespace Domain.Services.ServerManagement;

public sealed class DeleteServerContext
{
    public Server Server { get; }
    public ReadOnlyCollection<VoiceChannel> VoiceChannels { get; }
    public ReadOnlyCollection<TextChannel> TextChannels { get; }
    public ReadOnlyCollection<Client> ActiveClients { get; }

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
        ValidateNoDuplicateClientIdsInList(clientsList, nameof(activeClients));
        Dictionary<ClientId, (UserId UserId, VoiceChannelId ChannelId)> fromVoice =
            BuildVoiceChannelClientIndex(voiceList);
        ValidateActiveClientsMatchVoiceState(fromVoice, clientsList);
        Server = server;
        VoiceChannels = new ReadOnlyCollection<VoiceChannel>(voiceList);
        TextChannels = new ReadOnlyCollection<TextChannel>(textList);
        ActiveClients = new ReadOnlyCollection<Client>(clientsList);
    }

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

    private static void ValidateNoDuplicateClientIdsInList(List<Client> clients, string paramName)
    {
        HashSet<ClientId> seen = [];
        foreach (Client c in clients)
        {
            if (!seen.Add(c.Id))
                throw new ArgumentException("Список клиентов содержит дубликат ClientId.", paramName);
        }
    }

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

    private static void ValidateActiveClientsMatchVoiceState(
        Dictionary<ClientId, (UserId UserId, VoiceChannelId ChannelId)> fromVoice,
        List<Client> activeClients)
    {
        if (fromVoice.Count != activeClients.Count)
        {
            throw new ArgumentException(
                $"Число активных клиентов ({activeClients.Count}) не совпадает с числом записей в голосовых каналах ({fromVoice.Count}).",
                nameof(activeClients));
        }

        Dictionary<ClientId, Client> byId = activeClients.ToDictionary(c => c.Id);
        foreach (KeyValuePair<ClientId, (UserId UserId, VoiceChannelId ChannelId)> kv in fromVoice)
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
