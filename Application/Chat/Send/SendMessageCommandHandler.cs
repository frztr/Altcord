using ApplicationLayer.Auth;
using ApplicationLayer.Chat.Auth;
using ApplicationLayer.Chat.Services;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services.Chat;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Chat.Send;

public sealed class SendMessageCommandHandler(
    ICurrentUser currentUser,
    IMessageRepository messageRepository,
    ChatService chatService,
    IChatAuthService chatAuthService,
    IUserRepository userRepository,
    IChatTargetResolver chatTargetResolver
) : IRequestHandler<SendMessageCommand, Result<SendMessageResultDto>>
{
    public async Task<Result<SendMessageResultDto>> Handle(SendMessageCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        User user = userRepository.GetById(currentUser.GetRequiredUserId());
        Result<IChat> resolveResult = await chatTargetResolver.Resolve(
            user,
            request.ChatId,
            createDialogueIfMissing: true,
            cancellationToken);
        if (resolveResult.IsFailure)
            return Result<SendMessageResultDto>.Failure(resolveResult.Error);
        IChat chat = resolveResult.Value;

        Result authResult = await chatAuthService.Authorize(
            chat,
            user.Id,
            cancellationToken);
        if (authResult.IsFailure)
            return Result<SendMessageResultDto>.Failure(authResult.Error);
        Result<List<MessageAttachment>> attachmentsResult = BuildAttachments(request.Attachments);
        if (attachmentsResult.IsFailure)
            return Result<SendMessageResultDto>.Failure(attachmentsResult.Error);
        Result<List<IResult<Message>>> sendResult =
            chatService.AddMessagesToChat(user.Id, chat, request.Text, attachmentsResult.Value);
        if (sendResult.IsFailure)
            return Result<SendMessageResultDto>.Failure(sendResult.Error);
        List<Guid> savedMessageIds = new();
        foreach (IResult<Message> messageResult in sendResult.Value.Where(x => x.IsSuccess))
        {
            Message message = messageResult.Value;
            messageRepository.Add(message);
            savedMessageIds.Add(message.Id.Value);
        }

        if (savedMessageIds.Count == 0)
            return Result<SendMessageResultDto>.Failure("Не удалось отправить ни одного сообщения.");
        return Result<SendMessageResultDto>.Success(new SendMessageResultDto(savedMessageIds));
    }

    private Result<List<MessageAttachment>> BuildAttachments(List<SendMessageAttachmentDto>? attachments)
    {
        if (attachments is null || attachments.Count == 0)
            return Result<List<MessageAttachment>>.Success([]);
        List<MessageAttachment> result = [];
        foreach (SendMessageAttachmentDto dto in attachments)
        {
            MessageAttachmentType type = dto.Type.ToLowerInvariant() switch
            {
                "image" => MessageAttachmentType.IMAGE,
                "file" => MessageAttachmentType.FILE,
                _ => (MessageAttachmentType)(-1)
            };
            if (!Enum.IsDefined(type))
                return Result<List<MessageAttachment>>.Failure($"Неизвестный тип вложения: {dto.Type}.");
            Result<MessageAttachment> createAttachmentResult = MessageAttachment.Create(type, dto.Src, dto.Size);
            if (createAttachmentResult.IsFailure)
                return Result<List<MessageAttachment>>.Failure(createAttachmentResult.Error);
            result.Add(createAttachmentResult.Value);
        }

        return Result<List<MessageAttachment>>.Success(result);
    }
}