using ApplicationLayer.Server.Delete;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Server.Deleted;
using ApplicationTests.Socket;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Repositories;
using Infrastructure.Background;
using Infrastructure.Persistence.Entities;
using Infrastructure.Socket;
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

    private ISocketSessionService SocketSessionService => GetService<ISocketSessionService>();
    
    private ServerMembershipCleanupRunner Runner => GetService<ServerMembershipCleanupRunner>();

    private CapturingSocketPushGateway Gateway => GetService<CapturingSocketPushGateway>();

    protected override void ConfigureServices(IServiceCollection services, PostgresFixture fixture)
    {
        services.AddPostgresAppDbContextForTests(fixture.ConnectionString);
        services.AddInfrastructureMappingsForTests();
        services.AddInfrastructureRepositoriesForTests();
        services.AddSingleton<ServerMembershipCleanupRunner>();
        services.AddSingleton<IServerMembershipCleanupRunner>(sp =>
            sp.GetRequiredService<ServerMembershipCleanupRunner>());
        services.AddSingleton<ISocketSessionService, InMemorySocketSessionService>();
        services.AddSingleton<CapturingSocketPushGateway>();
        services.AddSingleton<ISocketPushGateway>(sp => sp.GetRequiredService<CapturingSocketPushGateway>());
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
        SocketSessionService.Bind("c-a", new ClientId(Guid.NewGuid()), userA);
        SocketSessionService.Bind("c-b", new ClientId(Guid.NewGuid()), userB);
        await Runner.RunToCompletionForTestsAsync(serverId);
        Assert.Single(Gateway.Calls);
        var (connectionIds, method, payload) = Gateway.Calls[0];
        Assert.Equal("server.deleted", method);
        Assert.Contains("c-a", connectionIds);
        Assert.Contains("c-b", connectionIds);
        ServerDeletedSocketDto dto = Assert.IsType<ServerDeletedSocketDto>(payload);
        Assert.Equal(serverId.Value, dto.ServerId);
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