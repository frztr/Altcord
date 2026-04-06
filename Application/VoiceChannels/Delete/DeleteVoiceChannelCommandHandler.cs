using ApplicationLayer.Auth;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.ChannelManagement;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.VoiceChannels.Delete;

public sealed class DeleteVoiceChannelCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IServerRepository serverRepository,
    IVoiceChannelRepository voiceChannelRepository,
    IClientRepository clientRepository,
    ChannelManagementService channelManagementService
) : IRequestHandler<DeleteVoiceChannelCommand, Result>
{
    public Task<Result> Handle(DeleteVoiceChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId currentUserId = currentUser.GetRequiredUserId();
        User? user = userRepository.FindById(currentUserId);
        if (user is null)
            throw new EntityNotFoundException(typeof(User), currentUserId);
        VoiceChannel channel = voiceChannelRepository.GetById(new VoiceChannelId(request.VoiceChannelId));
        Domain.Aggregates.Server.Server server = serverRepository.GetById(channel.ServerId); 
        List<Client> activeClients = clientRepository
            .FindConnectedToVoiceChats([channel.VoiceChatId])
            .ToList();
        Result<DeleteVoiceChannelResult> deleteResult = channelManagementService.DeleteVoiceChannel(
            new DeleteVoiceChannelContext(server, channel, user, activeClients));
        if (deleteResult.IsFailure)
            return Task.FromResult(Result.Failure(deleteResult.Error));
        deleteResult.Value.DisconnectedClients.ForEach(clientRepository.Save);
        voiceChannelRepository.Delete(channel);
        serverRepository.Save(server);
        return Task.FromResult(Result.Success());
    }
}