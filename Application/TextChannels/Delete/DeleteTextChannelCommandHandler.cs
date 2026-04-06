using ApplicationLayer.Auth;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.ChannelManagement;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.TextChannels.Delete;

public sealed class DeleteTextChannelCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IServerRepository serverRepository,
    ITextChannelRepository textChannelRepository,
    ChannelManagementService channelManagementService
) : IRequestHandler<DeleteTextChannelCommand, Result>
{
    public Task<Result> Handle(DeleteTextChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId currentUserId = currentUser.GetRequiredUserId();
        User? user = userRepository.FindById(currentUserId);
        if (user is null)
            throw new EntityNotFoundException(typeof(User), currentUserId);
        TextChannel channel = textChannelRepository.GetById(new TextChannelId(request.TextChannelId));
        Domain.Aggregates.Server.Server server = serverRepository.GetById(channel.ServerId);
        Result deleteResult = channelManagementService.DeleteTextChannel(
            new DeleteTextChannelContext(server, channel, user));
        if (deleteResult.IsFailure)
            return Task.FromResult(Result.Failure(deleteResult.Error));
        textChannelRepository.Delete(channel);
        serverRepository.Save(server);
        return Task.FromResult(Result.Success());
    }
}