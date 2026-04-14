using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;

namespace Domain.Services.ServerManagement;

public sealed class ServerLeaveContext
{
    public User LeavingUser { get; }
    public Server Server { get; }
    public IReadOnlyList<VoiceChannel> VoiceChannels { get; }
    public IReadOnlyList<Client> ActiveClients { get; }
    public ServerLeaveContext(
        User leavingUser,
        Server server,
        IReadOnlyList<VoiceChannel> voiceChannels,
        IReadOnlyList<Client> activeClients)
    {
        ArgumentNullException.ThrowIfNull(leavingUser);
        ArgumentNullException.ThrowIfNull(server);
        ArgumentNullException.ThrowIfNull(voiceChannels);
        ArgumentNullException.ThrowIfNull(activeClients);
        if (voiceChannels.Any(ch => !Equals(ch.ServerId, server.Id)))
            throw new ArgumentException("Все голосовые каналы должны принадлежать переданному серверу.", nameof(voiceChannels));
        if (activeClients.Any(c => !Equals(c.UserId, leavingUser.Id)))
            throw new ArgumentException("ActiveClients должен содержать только клиентов уходящего пользователя.", nameof(activeClients));
        HashSet<IVoiceChatId> serverVoiceChatIds = voiceChannels
            .Select(ch => ch.VoiceChatId)
            .ToHashSet();
        if (activeClients.Any(c => c.VoiceChatId is null || !serverVoiceChatIds.Contains(c.VoiceChatId)))
            throw new ArgumentException("ActiveClients должен содержать только клиентов, подключенных к voice-каналам этого сервера.", nameof(activeClients));
        LeavingUser = leavingUser;
        Server = server;
        VoiceChannels = voiceChannels;
        ActiveClients = activeClients;
    }
}
