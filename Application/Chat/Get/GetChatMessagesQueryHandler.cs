using ApplicationLayer.Auth;
using ApplicationLayer.Chat.Auth;
using ApplicationLayer.Chat.Services;
using ApplicationLayer.Files;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Chat.Get;

public sealed class GetChatMessagesQueryHandler(
    ICurrentUser currentUser,
    IMessageRepository messageRepository,
    IChatAuthService chatAuthService,
    IUserRepository userRepository,
    IChatTargetResolver chatTargetResolver,
    IFileUrlSigner fileUrlSigner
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
        Result authResult = await chatAuthService.Authorize(chat, actorId, cancellationToken);
        if (authResult.IsFailure)
            return Result<GetChatMessagesResultDto>.Failure(authResult.Error);
        int safeLimit = request.Limit <= 0 ? 50 : Math.Min(request.Limit, 50);
        List<Message> messages = messageRepository
            .GetByChatId(chat.ChatId, safeLimit, request.Skip)
            .ToList();
        List<ChatMessageDto> messageDtos = new(messages.Count);
        foreach (Message message in messages)
            messageDtos.Add(await ToDtoAsync(message, cancellationToken));
        long totalCount = messageRepository.CountByChatId(chat.ChatId);
        return Result<GetChatMessagesResultDto>.Success(
            new GetChatMessagesResultDto(messageDtos, totalCount));
    }
    
    private async Task<ChatMessageDto> ToDtoAsync(
        Message message,
        CancellationToken ct)
    {
        return message switch
        {
            TextMessage text => new ChatMessageDto(
                text.Id.Value,
                text.From.Value,
                text.DateTimeSent ?? DateTime.UtcNow,
                "text",
                text.Text,
                []),
            ImageMessage image => new ChatMessageDto(
                image.Id.Value,
                image.From.Value,
                image.DateTimeSent ?? DateTime.UtcNow,
                "image",
                null,
                await ToAttachmentDtosAsync(image.Attachments, ct)),
            FileMessage file => new ChatMessageDto(
                file.Id.Value,
                file.From.Value,
                file.DateTimeSent ?? DateTime.UtcNow,
                "file",
                null,
                await ToAttachmentDtosAsync(file.Attachments, ct)),
            _ => throw new NotSupportedException($"Unsupported message type: {message.GetType().Name}")
        };
    }
    private async Task<List<ChatMessageAttachmentDto>> ToAttachmentDtosAsync(
        IReadOnlyList<MessageAttachment> attachments,
        CancellationToken ct)
    {
        List<ChatMessageAttachmentDto> result = new(attachments.Count);
        foreach (MessageAttachment attachment in attachments)
        {
            string signedUrl = await fileUrlSigner.GetReadUrlAsync(attachment.Src, ct);
            result.Add(new ChatMessageAttachmentDto(
                attachment.Type == MessageAttachmentType.IMAGE ? "image" : "file",
                signedUrl,
                attachment.Size
            ));
        }
        return result;
    }
}