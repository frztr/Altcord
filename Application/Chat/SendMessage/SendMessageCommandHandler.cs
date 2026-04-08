using ApplicationLayer.Auth;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Entities;
using Domain.Entities.Channel;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Services.ChannelManagement;
using Domain.Services.Chat;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Chat.SendMessage;

public sealed class SendMessageCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IChatRepository chatRepository,
    IServerRepository serverRepository,
    IMessageRepository messageRepository,
    ChannelManagementService channelManagementService,
    ChatService chatService
) : IRequestHandler<SendMessageCommand, Result<SendMessageResultDto>>
{
    private sealed class AnyChatId(Guid id) : GuidIdentity(id), IChatId;

    public Task<Result<SendMessageResultDto>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId actorId = currentUser.GetRequiredUserId();
        User actor = userRepository.GetById(actorId);
        IChat chat = chatRepository.GetById(new AnyChatId(request.ChatId));
        Result<List<MessageAttachment>> attachmentsResult = BuildAttachments(request.Attachments);
        if (attachmentsResult.IsFailure)
            return Task.FromResult(Result<SendMessageResultDto>.Failure(attachmentsResult.Error));
        Result<List<IResult<Message>>> sendResult = chat switch
        {
            Channel channel => SendToChannel(channel, actor, request.Text, attachmentsResult.Value),
            Room room => SendToRoom(room, actor, request.Text, attachmentsResult.Value),
            _ => Result<List<IResult<Message>>>.Failure($"Неподдерживаемый тип чата: {chat.GetType().Name}.")
        };
        if (sendResult.IsFailure)
            return Task.FromResult(Result<SendMessageResultDto>.Failure(sendResult.Error));
        List<Guid> savedMessageIds = new();
        foreach (IResult<Message> messageResult in sendResult.Value.Where(x => x.IsSuccess))
        {
            Message message = messageResult.Value;
            messageRepository.Add(message);
            savedMessageIds.Add(message.Id.Value);
        }

        if (savedMessageIds.Count == 0)
            return Task.FromResult(
                Result<SendMessageResultDto>.Failure("Не удалось отправить ни одного сообщения."));
        return Task.FromResult(Result<SendMessageResultDto>.Success(new SendMessageResultDto(savedMessageIds)));
    }

    private Result<List<IResult<Message>>> SendToChannel(
        Channel channel,
        User actor,
        string text,
        List<MessageAttachment> attachments)
    {
        Domain.Aggregates.Server.Server server = serverRepository.GetById(channel.ServerId);
        return channelManagementService.SendMessage(
            new ChannelAuthContext(actor, server, channel),
            text,
            attachments
        );
    }

    private Result<List<IResult<Message>>> SendToRoom(
        Room room,
        User actor,
        string text,
        List<MessageAttachment> attachments)
    {
        if (!room.HasMember(actor))
            return Result<List<IResult<Message>>>.Failure("Пользователь не состоит в данном чате.");
        return chatService.AddMessagesToChat(actor.Id, room, text, attachments);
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