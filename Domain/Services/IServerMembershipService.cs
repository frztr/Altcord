using Domain.Aggregates.Server;

namespace Domain.Services;

public interface IServerMembershipService
{
    public long GetMemberCount(ServerId serverId);
}