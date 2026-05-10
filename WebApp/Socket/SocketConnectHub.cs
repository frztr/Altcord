using ApplicationLayer.Socket.Register;
using ApplicationLayer.Socket.Unregister;
using Domain.Aggregates.Client;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace WebApp.Socket;

[Authorize]
public sealed class SocketConnectHub(IMediator mediator) : Hub
{
    public override async Task OnConnectedAsync()
    {
        Result<ClientId> result = await mediator.Send(
            new RegisterClientCommand(Context.ConnectionId));
        if (result.IsSuccess)
        {
            await Clients.Caller.SendAsync("client.registered", result.Value.Value);
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await mediator.Send(new UnregisterClientCommand(Context.ConnectionId));
        await base.OnDisconnectedAsync(exception);
    }
}