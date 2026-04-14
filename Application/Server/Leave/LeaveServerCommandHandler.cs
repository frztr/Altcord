using ApplicationLayer.Auth;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services.ServerManagement;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.Leave;

public sealed class LeaveServerCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IServerRepository serverRepository,
    IVoiceChannelRepository voiceChannelRepository,
    IClientRepository clientRepository,
    ServerManagementService serverManagementService
) : IRequestHandler<LeaveServerCommand, Result>
{
    public Task<Result> Handle(LeaveServerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId actorId = currentUser.GetRequiredUserId();
        User actor = userRepository.GetById(actorId);
        Domain.Aggregates.Server.Server server = serverRepository.GetById(new ServerId(request.ServerId));
        List<VoiceChannel> voiceChannels = voiceChannelRepository.GetAllById(server.VoiceChannels).ToList();
        List<Client> activeClients = clientRepository
            .FindConnectedToVoiceChats(voiceChannels.Select(x => x.VoiceChatId).ToList())
            .Where(c => Equals(c.UserId, actor.Id))
            .ToList();
        Result<LeaveServerResult> leaveResult = serverManagementService.LeaveServer(
            new ServerLeaveContext(actor, server, voiceChannels, activeClients));
        if (leaveResult.IsFailure)
            return Task.FromResult(Result.Failure(leaveResult.Error));
        leaveResult.Value.DisconnectedClients.ForEach(clientRepository.Save);
        userRepository.Save(leaveResult.Value.LeftUser);
        voiceChannels.ForEach(voiceChannelRepository.Save);
        return Task.FromResult(Result.Success());
    }
}