using ApplicationLayer.Socket.Abstractions;
using Domain.Aggregates.Client;
using Domain.Repositories;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Socket.Unregister;

public sealed class UnregisterClientCommandHandler(
    ISocketSessionService socketSessionService,
    IClientRepository clientRepository
) : IRequestHandler<UnregisterClientCommand, Result>
{
    public Task<Result> Handle(UnregisterClientCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ConnectionId))
            return Task.FromResult(Result.Failure("ConnectionId is required."));
        ClientId? clientId = socketSessionService.Unbind(request.ConnectionId);
        if (clientId != null)
        {
            Client? client = clientRepository.FindById(clientId);
            if (client != null)
                clientRepository.Delete(client);
        }

        return Task.FromResult(Result.Success());
    }
}