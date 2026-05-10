using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Voice.Disconnect;
using Domain.Aggregates.Client;
using Domain.Repositories;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Socket.Unregister;

public sealed class UnregisterClientCommandHandler(
    ISocketSessionService socketSessionService,
    IClientRepository clientRepository,
    IMediator mediator
) : IRequestHandler<UnregisterClientCommand, Result>
{
    public async Task<Result> Handle(UnregisterClientCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ConnectionId))
            return Result.Failure("ConnectionId is required.");
        ClientId? clientId = socketSessionService.Unbind(request.ConnectionId);
        if (clientId is null)
            return Result.Success();
        Client? client = clientRepository.FindById(clientId);
        if (client is null)
            return Result.Success();
        if (client.VoiceChatId is not null)
        {
            Result disconnectResult = await mediator.Send(
                new DisconnectVoiceCommand(client.Id.Value),
                cancellationToken);
            if (disconnectResult.IsFailure)
                return Result.Failure(disconnectResult.Error);
        }
        clientRepository.Delete(client);
        return Result.Success();
    }
}