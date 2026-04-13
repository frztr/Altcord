using ApplicationLayer.Auth;
using Domain;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.User;
using Domain.Entities.Channel;
using Domain.Errors;
using Domain.Events.Message;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Chat.Delete;

public sealed class DeleteMessageCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IMessageRepository messageRepository,
    IChatRepository chatRepository,
    IServerRepository serverRepository,
    ChannelAuthService channelAuthService,
    IDomainEventSink domainEventSink
) : IRequestHandler<DeleteMessageCommand, Result>
{
    public Task<Result> Handle(DeleteMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId actorId = currentUser.GetRequiredUserId();
        User? actor = userRepository.FindById(actorId);
        if (actor is null)
            throw new EntityNotFoundException(typeof(User), actorId);
        Message message = messageRepository.GetById(new MessageId(request.MessageId));
        if (!Equals(message.From, actorId))
        {
            IChat chat = chatRepository.GetById(message.ChatId);
            if (chat is not Channel channel)
                return Task.FromResult(Result.Failure("Удалить чужое сообщение в этом чате нельзя."));
            Domain.Aggregates.Server.Server server = serverRepository.GetById(channel.ServerId);
            Result<List<ChannelPermission>> auth = channelAuthService.Authorize(
                new ChannelAuthContext(actor, server, channel));
            if (auth.IsFailure)
                return Task.FromResult(Result.Failure(auth.Error));
            if (!auth.Value.Contains(ChannelPermission.MANAGING_MESSAGES))
                return Task.FromResult(Result.Failure("Недостаточно прав для удаления чужого сообщения."));
        }

        Result markResult = message.MarkAsDeleted();
        if (markResult.IsFailure)
            return Task.FromResult(Result.Failure(markResult.Error));
        messageRepository.Save(message);
        domainEventSink.Enqueue(new MessageDeletedEvent(message.Id, message.ChatId));
        return Task.FromResult(Result.Success());
    }
}