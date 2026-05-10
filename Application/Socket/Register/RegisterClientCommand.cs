using Domain.Aggregates.Client;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Socket.Register;

public sealed record RegisterClientCommand(string ConnectionId) : IRequest<Result<ClientId>>;
