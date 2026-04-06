using ApplicationLayer.Auth;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services.ServerManagement;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.Delete;

public sealed class DeleteServerCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IServerRepository serverRepository,
    IVoiceChannelRepository voiceChannelRepository,
    ITextChannelRepository textChannelRepository,
    IClientRepository clientRepository,
    ServerManagementService serverManagementService
) : IRequestHandler<DeleteServerCommand, Result>
{
    public Task<Result> Handle(DeleteServerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        User user = userRepository.GetById(currentUser.GetRequiredUserId());
        Domain.Aggregates.Server.Server server = serverRepository.GetById(new ServerId(request.ServerId));

        List<VoiceChannel> voiceChannels = voiceChannelRepository.GetAllById(server.VoiceChannels).ToList();
        List<TextChannel> textChannels = textChannelRepository.GetAllById(server.TextChannels).ToList();
        List<Client> activeClients =
            clientRepository.FindConnectedToVoiceChats(voiceChannels.Select(x => x.VoiceChatId).ToList()).ToList();

        Result<DeleteServerResult> deleteServerResult = serverManagementService.DeleteServer(
            user,
            new DeleteServerContext(server, voiceChannels, textChannels, activeClients));

        if (deleteServerResult.IsFailure)
            return Task.FromResult(Result.Failure(deleteServerResult.Error));

        DeleteServerResult deleteServerResultDto = deleteServerResult.Value;

        deleteServerResultDto.DisconnectedClients.ForEach(clientRepository.Save);
        deleteServerResultDto.DeletedTextChannels.ForEach(textChannelRepository.Delete);
        deleteServerResultDto.DeletedVoiceChannels.ForEach(voiceChannelRepository.Delete);
        serverRepository.Delete(deleteServerResultDto.DeletedServer);
        
        return Task.FromResult(Result.Success());
    }
}