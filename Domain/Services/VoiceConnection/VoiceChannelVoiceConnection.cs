using Domain.Aggregates.Server;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;

namespace Domain.Services.VoiceConnection;

public class VoiceChannelVoiceConnection : IVoiceConnection
{
    public Server Server { get; }

    public VoiceChannel VoiceChannel { get; }

    public IVoiceChat VoiceChat => VoiceChannel;

    public VoiceChannelVoiceConnection(Server server, VoiceChannel voiceChannel)
    {
        ArgumentNullException.ThrowIfNull(server);
        ArgumentNullException.ThrowIfNull(voiceChannel);
        if (!Equals(voiceChannel.ServerId, server.Id))
            throw new InvalidOperationException("ServerId must be equal to VoiceChannelServerId.");
        Server = server;
        VoiceChannel = voiceChannel;
    }
}
