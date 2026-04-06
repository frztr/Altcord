using ApplicationLayer.Auth;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Services.ServerAuth;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.Get;

public sealed class GetServerQueryHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IServerRepository serverRepository,
    ITextChannelRepository textChannelRepository,
    IVoiceChannelRepository voiceChannelRepository,
    ServerAuthService serverAuthService,
    ChannelAuthService channelAuthService
) : IRequestHandler<GetServerQuery, Result<ServerDetailsDto>>
{
    public Task<Result<ServerDetailsDto>> Handle(GetServerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId currentUserId = currentUser.GetRequiredUserId();
        User? actor = userRepository.FindById(currentUserId);
        if (actor is null)
            throw new EntityNotFoundException(typeof(User), currentUserId);
        Domain.Aggregates.Server.Server server = serverRepository.GetById(new ServerId(request.ServerId));
        Result<List<ServerPermission>> serverAuthResult =
            serverAuthService.Authorize(new ServerAuthContext(actor, server));
        if (serverAuthResult.IsFailure)
            return Task.FromResult(Result<ServerDetailsDto>.Failure(serverAuthResult.Error));
        List<Domain.Aggregates.TextChannel.TextChannel> textChannels =
            textChannelRepository.GetAllById(server.TextChannels).ToList();
        List<VoiceChannel> voiceChannels =
            voiceChannelRepository.GetAllById(server.VoiceChannels).ToList();
        Dictionary<VoiceChannelId, bool> canSeeClientsByChannel = new();
        HashSet<UserId> userIdsToLoad = new();
        foreach (VoiceChannel channel in voiceChannels)
        {
            Result<List<ChannelPermission>> channelAuthResult =
                channelAuthService.Authorize(new ChannelAuthContext(actor, server, channel));
            bool canSeeClients = channelAuthResult.IsSuccess;
            canSeeClientsByChannel[channel.Id] = canSeeClients;
            if (!canSeeClients)
                continue;
            foreach (var voiceClient in channel.Clients)
                userIdsToLoad.Add(voiceClient.UserId);
        }

        Dictionary<UserId, User> usersById = userRepository
            .GetAllById(userIdsToLoad)
            .ToDictionary(u => u.Id, u => u);
        List<TextChannelDetailsDto> textDtos = textChannels
            .Select(c => new TextChannelDetailsDto(c.Id.Value, c.Name, c.IsPrivate))
            .ToList();
        List<VoiceChannelDetailsDto> voiceDtos = voiceChannels
            .Select(channel =>
            {
                bool canSeeClients = canSeeClientsByChannel[channel.Id];
                List<ActiveVoiceClientDto> clients = new();
                if (canSeeClients)
                {
                    foreach (var client in channel.Clients)
                    {
                        if (!usersById.TryGetValue(client.UserId, out User? u))
                            continue;
                        clients.Add(new ActiveVoiceClientDto(
                            client.ClientId.Value,
                            client.UserId.Value,
                            u.Name,
                            u.Avatar
                        ));
                    }
                }

                return new VoiceChannelDetailsDto(
                    channel.Id.Value,
                    channel.Name,
                    channel.IsPrivate,
                    clients
                );
            })
            .ToList();
        ServerDetailsDto dto = new(
            server.Id.Value,
            server.Name,
            textDtos,
            voiceDtos
        );
        return Task.FromResult(Result<ServerDetailsDto>.Success(dto));
    }
}