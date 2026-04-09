using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Chat.Delete;

public sealed record DeleteMessageCommand(Guid MessageId) : IRequest<Result>, IAuthenticatedRequest;