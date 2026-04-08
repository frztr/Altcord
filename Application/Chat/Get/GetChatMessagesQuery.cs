using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Chat.Get;

public sealed record GetChatMessagesQuery(
    Guid ChatId,
    int Limit = 50,
    int Skip = 0
) : IRequest<Result<GetChatMessagesResultDto>>, IAuthenticatedRequest;