using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Socket.Unregister;

public sealed record UnregisterClientCommand(string ConnectionId) : IRequest<Result>;