using ApplicationLayer.Server.Delete;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Repositories;
using Infrastructure.Background;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.DependencyInjection;
using Testing.Fixtures;
using Testing.Integration;

namespace ApplicationTests.Background;

public sealed class ServerMembershipCleanupRunnerIntegrationTests(PostgresFixture postgresFixture)
    : PostgresIntegrationTestBase(postgresFixture)
{
    protected override bool UseDatabaseTransaction => false;
    protected override void ConfigureServices(IServiceCollection services, PostgresFixture fixture)
    {
        services.AddPostgresAppDbContextForTests(fixture.ConnectionString);
        services.AddInfrastructureMappingsForTests();
        services.AddInfrastructureRepositoriesForTests();
        services.AddSingleton<ServerMembershipCleanupRunner>();
        services.AddSingleton<IServerMembershipCleanupRunner>(sp =>
            sp.GetRequiredService<ServerMembershipCleanupRunner>());
    }
    
    [Fact]
    public async Task RunToCompletionForTestsAsyncClearsMembershipsUsingNewScopePerBatch()
    {
        ServerId serverId = new(Guid.NewGuid());
        UserId userA = new(Guid.NewGuid());
        UserId userB = new(Guid.NewGuid());
        var userEntityA = new UserEntity { Id = userA, Name = "a", Avatar = string.Empty };
        userEntityA.Servers.Add(new UserServerMembershipEntity { UserId = userA, ServerId = serverId });
        var userEntityB = new UserEntity { Id = userB, Name = "b", Avatar = string.Empty };
        userEntityB.Servers.Add(new UserServerMembershipEntity { UserId = userB, ServerId = serverId });
        DbContext.Users.Add(userEntityA);
        DbContext.Users.Add(userEntityB);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        ServerMembershipCleanupRunner runner = GetService<ServerMembershipCleanupRunner>();
        await runner.RunToCompletionForTestsAsync(serverId);
        Assert.Equal(
            0,
            await DbContext.Set<UserServerMembershipEntity>()
                .AsNoTracking()
                .CountAsync(m => m.ServerId == serverId)
        );
        IUserRepository userRepo = GetService<IUserRepository>();
        User? a = userRepo.FindById(userA);
        User? b = userRepo.FindById(userB);
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.DoesNotContain(serverId, a!.Servers);
        Assert.DoesNotContain(serverId, b!.Servers);
        DbContext.Users.RemoveRange(
            await DbContext.Users.Where(u => u.Id == userA || u.Id == userB).ToListAsync()
        );
        await DbContext.SaveChangesAsync();
    }
}