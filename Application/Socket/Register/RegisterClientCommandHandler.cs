using ApplicationLayer.Auth;
using ApplicationLayer.Socket.Abstractions;
using Domain.Aggregates.Client;
using Domain.Repositories;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Socket.Register;

public sealed class RegisterClientCommandHandler(
    ICurrentUser currentUser,
    IClientRepository clientRepository,
    ISocketSessionService socketSessionService
) : IRequestHandler<RegisterClientCommand, Result>
{
    public Task<Result> Handle(
        RegisterClientCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ConnectionId))
            return Task.FromResult(Result.Failure("ConnectionId is required."));
        var userId = currentUser.GetRequiredUserId();
        var create = Client.Create(clientRepository.GetNextId(), userId);
        if (create.IsFailure)
            return Task.FromResult(Result.Failure(create.Error));
        Client client = create.Value;
        clientRepository.Add(client);
        socketSessionService.Bind(request.ConnectionId, client.Id, userId);
        return Task.FromResult(Result.Success());
    }
}