using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Services.ServerAuth;

public class ServerAuthContext
{
    public User User { get; }

    public Server Server { get; }

    public ServerAuthContext(User user, Server server)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(server);
        this.User = user;
        this.Server = server;
    }
}
