using ApplicationLayer.Users.GetInfo;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Persistence.Repositories;

public sealed class ServerRepository(AppDbContext db, ServerMapper serverMapper)
    : IServerRepository, IUserServersReadService, IServerMembershipService, IServerMembershipUserIdBatchReader
{
    public ServerId GetNextId() => new(Guid.NewGuid());

    public Server GetById(ServerId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(Server), id);

    private IIncludableQueryable<ServerEntity, ICollection<VoiceChannelEntity>> GetBaseScope() => db.Servers
        .Include(x => x.TextChannels)
        .Include(x => x.VoiceChannels);

    public Server? FindById(ServerId id)
    {
        ServerEntity? entity = GetBaseScope()
            .FirstOrDefault(x => x.Id.Equals(id));
        if (entity is null) return null;
        return serverMapper.ToDomain(entity);
    }

    public IEnumerable<Server> GetAllById(IEnumerable<ServerId> ids) => GetBaseScope()
        .Where(x => ids.ToHashSet().Contains(x.Id)).AsEnumerable()
        .Select(serverMapper.ToDomain).ToList();

    public void Add(Server aggregate)
    {
        db.Servers.Add(serverMapper.ToEntity(aggregate));
        db.SaveChanges();
    }

    public void Delete(Server aggregate)
    {
        ServerEntity? entity = db.Servers.FirstOrDefault(x => x.Id.Equals(aggregate.Id));
        if (entity is null) return;
        db.Servers.Remove(entity);
        db.SaveChanges();
    }

    public void Save(Server aggregate)
    {
        ServerEntity existing = db.Servers.FirstOrDefault(x => x.Id.Equals(aggregate.Id))
                                ?? throw new EntityNotFoundException(typeof(Server), aggregate.Id);
        serverMapper.ApplyToTracked(aggregate, existing);
        db.SaveChanges();
    }

    public async Task<IReadOnlyList<UserServerDto>> GetUserServers(UserId userId)
    {
        IReadOnlyList<UserServerDto> servers = await
            db.Set<UserServerMembershipEntity>()
                .Where(e => e.UserId == userId)
                .Join(
                    db.Servers,
                    membership => membership.ServerId,
                    server => server.Id,
                    (membership, server) => new UserServerDto(server.Id.Value, server.Name)).ToListAsync();
        return servers;
    }

    public long GetMemberCount(ServerId serverId) =>
        db.Set<UserServerMembershipEntity>().LongCount(e => e.ServerId == serverId);

    public async Task<IReadOnlyList<UserId>> GetMemberUserIdsAsync(ServerId serverId, CancellationToken ct) =>
        await db.Set<UserServerMembershipEntity>()
            .AsNoTracking()
            .Where(m => m.ServerId == serverId)
            .Select(m => m.UserId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<UserId>> GetNextMemberUserIdsAsync(ServerId serverId, int batchSize,
        CancellationToken cancellationToken = default) => await db.Set<UserServerMembershipEntity>()
        .AsNoTracking()
        .Where(m => m.ServerId == serverId)
        .Take(batchSize)
        .Select(m => m.UserId)
        .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UserId>> GetMemberUserIdsPageAsync(
        ServerId serverId,
        UserId? afterUserId,
        int batchSize,
        CancellationToken cancellationToken = default)
    {
        if (afterUserId is null)
        {
            return await db.Set<UserServerMembershipEntity>()
                .AsNoTracking()
                .Where(m => m.ServerId == serverId)
                .OrderBy(m => m.UserId)
                .Take(batchSize)
                .Select(m => m.UserId)
                .ToListAsync(cancellationToken);
        }
        Guid serverGuid = serverId.Value;
        Guid afterGuid = afterUserId.Value;
        return await db.Set<UserServerMembershipEntity>()
            .FromSqlInterpolated(
                $"""
                 SELECT * FROM user_server_memberships
                 WHERE "ServerId" = {serverGuid} AND "UserId" > {afterGuid}
                 ORDER BY "UserId"
                 LIMIT {batchSize}
                 """)
            .AsNoTracking()
            .Select(m => m.UserId)
            .ToListAsync(cancellationToken);
    }
}