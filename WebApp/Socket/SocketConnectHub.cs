using ApplicationLayer.Socket.Register;
using ApplicationLayer.Socket.Unregister;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace WebApp.Socket;

[Authorize]
public sealed class SocketConnectHub(IMediator mediator) : Hub
{
    public override async Task OnConnectedAsync()
    {
        await mediator.Send(new RegisterClientCommand(Context.ConnectionId));
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await mediator.Send(new UnregisterClientCommand(Context.ConnectionId));
        await base.OnDisconnectedAsync(exception);
    }
}