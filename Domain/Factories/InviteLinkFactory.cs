using Domain.Aggregates.InviteLinkAggregate;
using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.UserAggregate;

namespace Domain.Factories;

public class InviteLinkFactory
{
    public InviteLink Create(
        InviteLinkId id,
        Server server,
        User user,
        DateTime? expired
    )
    {
        if (!user.Servers.Contains(server.Id))
            throw new Exception("Пользователь не может создать приглашение на данном сервере.");
        return new InviteLink(
            id,
            server.Id,
            expired
        );
    }
}