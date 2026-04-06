using ApplicationLayer.Auth;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.ChannelManagement;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.TextChannels.Create;

public sealed class CreateTextChannelCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IServerRepository serverRepository,
    ITextChannelRepository textChannelRepository,
    ChannelManagementService channelManagementService
) : IRequestHandler<CreateTextChannelCommand, Result<CreatedTextChannelDto>>
{
    public Task<Result<CreatedTextChannelDto>> Handle(
        CreateTextChannelCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId currentUserId = currentUser.GetRequiredUserId();
        User? user = userRepository.FindById(currentUserId);
        if (user is null)
            throw new EntityNotFoundException(typeof(User), currentUserId);
        Domain.Aggregates.Server.Server server = serverRepository.GetById(new ServerId(request.ServerId));
        Result<TextChannel> createResult = channelManagementService.CreateTextChannel(
            user,
            server,
            request.Name,
            request.IsPrivate
        );
        if (createResult.IsFailure)
            return Task.FromResult(Result<CreatedTextChannelDto>.Failure(createResult.Error));
        TextChannel channel = createResult.Value;
        textChannelRepository.Add(channel);
        serverRepository.Save(server);
        return Task.FromResult(
            Result<CreatedTextChannelDto>.Success(
                new CreatedTextChannelDto(
                    channel.Id.Value,
                    channel.Name,
                    channel.ServerId.Value,
                    channel.IsPrivate
                )
            )
        );
    }
}