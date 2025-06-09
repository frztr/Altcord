using Domain.Aggregates.ServerAggregate;

namespace Domain.Services;

public interface IServerMembershipService
{
    public long getMemberCount(ServerId serverId);
}