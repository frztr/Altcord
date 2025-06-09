using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.TextChannelAggregate;
using Domain.Events;

namespace Domain.Aggregates.UserAggregate;

public class UserId : AbstractIdentity<Guid>
{
    public UserId(Guid id) : base(id)
    {
    }

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        return this.Value.Equals(((UserId)obj).Value);
    }
}
public class User
{
    public User(
        UserId id,
        string name,
        string? avatar
    )
    {
        this.Id = id;
        this.Name = name;
        this.Avatar = avatar;
    }
    public UserId Id { get; set; }
    public string Name { get; set; }
    public string Avatar { get; set; }
    public ICollection<UserId> Friends { get; set; } = new List<UserId>();
    public ICollection<UserId> IncomingRequests { get; set; } = new List<UserId>();
    public ICollection<UserId> OutcomingRequests { get; set; } = new List<UserId>();
    public ICollection<Client> Clients { get; set; } = new List<Client>();
    public ICollection<ServerId> Servers { get; set; } = new List<ServerId>();
    public void JoinServer(Server server)
    {
        if (this.Servers.Count + 1 > 200)
            throw new Exception("Пользователь не может быть участником более 200 серверов.");
        this.Servers.Add(server.Id);
    }

    public void LeaveServer(Server server)
    {
        if (!this.Servers.Contains(server.Id))
            throw new Exception("Пользователь не является членом сервера.");
        if (server.Host == this.Id)
            throw new Exception("Владелец сервера не может покинуть сервер.");
        this.Servers.Remove(server.Id);
        DomainEventPublisher.Run(new UserLeftServerEvent(this.Id, server.Id));
    }
}