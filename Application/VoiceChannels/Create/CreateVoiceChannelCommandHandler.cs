using ApplicationLayer.Auth;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.ChannelManagement;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.VoiceChannels.Create;

public sealed class CreateVoiceChannelCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IServerRepository serverRepository,
    IVoiceChannelRepository voiceChannelRepository,
    ChannelManagementService channelManagementService
) : IRequestHandler<CreateVoiceChannelCommand, Result<CreatedVoiceChannelDto>>
{
    public Task<Result<CreatedVoiceChannelDto>> Handle(
        CreateVoiceChannelCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId userId = currentUser.GetRequiredUserId();
        User? user = userRepository.FindById(userId);
        if (user is null)
            throw new EntityNotFoundException(typeof(User), userId);
        Domain.Aggregates.Server.Server server = serverRepository.GetById(new ServerId(request.ServerId));
        Result<VoiceChannel> createResult = channelManagementService.CreateVoiceChannel(
            user,
            server,
            request.Name,
            request.IsPrivate
        );
        if (createResult.IsFailure)
            return Task.FromResult(Result<CreatedVoiceChannelDto>.Failure(createResult.Error));
        VoiceChannel voiceChannel = createResult.Value;
        voiceChannelRepository.Add(voiceChannel);
        serverRepository.Save(server);
        return Task.FromResult(
            Result<CreatedVoiceChannelDto>.Success(
                new CreatedVoiceChannelDto(
                    voiceChannel.Id.Value,
                    voiceChannel.Name,
                    voiceChannel.ServerId.Value,
                    voiceChannel.IsPrivate
                )
            )
        );
    }
}