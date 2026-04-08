using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Chat.SendMessage;

public sealed record SendMessageCommand(
    Guid ChatId,
    string Text = "",
    List<SendMessageAttachmentDto>? Attachments = null
) : IRequest<Result<SendMessageResultDto>>, IAuthenticatedRequest;