using Domain.Aggregates.Server;

namespace ApplicationLayer.Server.Delete;

public interface IServerMembershipCleanupRunner
{
    /// <summary>
    /// Запускает снятие членства на сервере в фоне.
    /// </summary>
    void Start(ServerId serverId);
}