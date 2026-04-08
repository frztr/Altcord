using ApplicationLayer.Auth;
using ApplicationLayer.Chat.Auth;
using ApplicationLayer.Chat.Services;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.User;
using Domain.Entities;
using Domain.Repositories;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Chat.Get;

public sealed class GetChatMessagesQueryHandler(
    ICurrentUser currentUser,
    IMessageRepository messageRepository,
    IChatAuthService chatAuthService,
    IUserRepository userRepository,
    IChatTargetResolver chatTargetResolver
) : IRequestHandler<GetChatMessagesQuery, Result<GetChatMessagesResultDto>>
{
    public async Task<Result<GetChatMessagesResultDto>> Handle(
        GetChatMessagesQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId actorId = currentUser.GetRequiredUserId();
        User user = userRepository.GetById(actorId);
        Result<IChat> resolveResult = await chatTargetResolver.Resolve(
            user,
            request.ChatId,
            createDialogueIfMissing: false,
            cancellationToken);
        if (resolveResult.IsFailure)
            return Result<GetChatMessagesResultDto>.Failure(resolveResult.Error);
        IChat chat = resolveResult.Value;
        Result authResult = await chatAuthService.Authorize(
            chat,
            actorId,
            cancellationToken);
        if (authResult.IsFailure)
            return Result<GetChatMessagesResultDto>.Failure(authResult.Error);
        int safeLimit = request.Limit <= 0 ? 50 : Math.Min(request.Limit, 50);
        List<Message> messages = messageRepository
            .GetByChatId(chat.ChatId, safeLimit, request.Skip)
            .ToList();
        List<ChatMessageDto> messageDtos = messages
            .Select(MessageToDto)
            .ToList();
        long totalCount = messageRepository.CountByChatId(chat.ChatId);
        return Result<GetChatMessagesResultDto>.Success(
            new GetChatMessagesResultDto(messageDtos, totalCount));
    }

    private static ChatMessageDto MessageToDto(Message message)
    {
        return message switch
        {
            TextMessage textMessage => new ChatMessageDto(
                textMessage.Id.Value,
                textMessage.From.Value,
                textMessage.DateTimeSent ?? DateTime.UtcNow,
                "text",
                textMessage.Text,
                []),
            ImageMessage imageMessage => new ChatMessageDto(
                imageMessage.Id.Value,
                imageMessage.From.Value,
                imageMessage.DateTimeSent ?? DateTime.UtcNow,
                "image",
                null,
                imageMessage.Attachments.Select(MessageAttachmentToAttachmentDto).ToList()),
            FileMessage fileMessage => new ChatMessageDto(
                fileMessage.Id.Value,
                fileMessage.From.Value,
                fileMessage.DateTimeSent ?? DateTime.UtcNow,
                "file",
                null,
                fileMessage.Attachments.Select(MessageAttachmentToAttachmentDto).ToList()),
            _ => throw new NotSupportedException($"Unsupported message type: {message.GetType().Name}")
        };
    }

    private static ChatMessageAttachmentDto MessageAttachmentToAttachmentDto(MessageAttachment attachment) =>
        new(
            attachment.Type == MessageAttachmentType.IMAGE ? "image" : "file",
            attachment.Src,
            attachment.Size
        );
}