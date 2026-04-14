using System.Threading.Channels;
using ApplicationLayer.DTO;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Server.BroadcastJob;
using ApplicationLayer.Socket.Server.Channel;
using ApplicationLayer.Socket.Server.MemberJoined;
using ApplicationLayer.Socket.Server.MemberLeaved;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Entities;
using Infrastructure.Socket;
using Infrastructure.Socket.Server;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Testing.DependencyInjection;
using Testing.Fixtures;
using Testing.Integration;

namespace ApplicationTests.Socket.Server;

public sealed class ServerBroadcastWorkerIntegrationTests(PostgresFixture postgresFixture)
    : PostgresIntegrationTestBase(postgresFixture)
{
    protected override bool UseDatabaseTransaction => false;
    private Channel<ServerBroadcastJob> BroadcastChannel => GetService<Channel<ServerBroadcastJob>>();
    private ISocketSessionService SocketSessionService => GetService<ISocketSessionService>();
    private CapturingSocketPushGateway Gateway => GetService<CapturingSocketPushGateway>();
    private IServiceScopeFactory ScopeFactory => GetService<IServiceScopeFactory>();
    private IServerMembershipUserIdBatchReader BatchReader => GetService<IServerMembershipUserIdBatchReader>();
    private AppDbContext Db => GetService<AppDbContext>();

    protected override void ConfigureServices(IServiceCollection services, PostgresFixture fixture)
    {
        services.AddPostgresAppDbContextForTests(fixture.ConnectionString);
        services.AddInfrastructureMappingsForTests();
        services.AddInfrastructureRepositoriesForTests();
        services.AddSingleton(Channel.CreateUnbounded<ServerBroadcastJob>());
        services.AddSingleton<ISocketSessionService, InMemorySocketSessionService>();
        services.AddSingleton<CapturingSocketPushGateway>();
        services.AddSingleton<ISocketPushGateway>(sp => sp.GetRequiredService<CapturingSocketPushGateway>());
    }

    [Fact]
    public async Task ChannelCreatedBroadcastDeliversToAllServerMembers()
    {
        Gateway.Calls.Clear();
        ServerId serverId = new(Guid.NewGuid());
        UserId userA = new(Guid.NewGuid());
        UserId userB = new(Guid.NewGuid());
        await SeedMemberships(serverId, userA, userB);
        await AssertMembershipCount(serverId, expectedCount: 2);
        SocketSessionService.Bind("conn-a", new ClientId(Guid.NewGuid()), userA);
        SocketSessionService.Bind("conn-b", new ClientId(Guid.NewGuid()), userB);
        using var worker = CreateWorker();
        await worker.StartAsync(CancellationToken.None);
        try
        {
            await BroadcastChannel.Writer.WriteAsync(
                new ChannelCreatedBroadcastJob(
                    serverId,
                    new TextChannelId(Guid.NewGuid()),
                    "general",
                    false,
                    "text"),
                CancellationToken.None);
            var (connections, payload) = await AssertEventuallyCall("channel.created");
            Assert.Contains("conn-a", connections);
            Assert.Contains("conn-b", connections);
            ChannelCreatedSocketDto dto = Assert.IsType<ChannelCreatedSocketDto>(payload);
            Assert.Equal(serverId.Value, dto.ServerId);
            Assert.Equal("general", dto.Name);
            Assert.False(dto.IsPrivate);
            Assert.Equal("text", dto.ChannelType);
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task ChannelDeletedBroadcastDeliversToAllServerMembers()
    {
        Gateway.Calls.Clear();
        ServerId serverId = new(Guid.NewGuid());
        UserId userA = new(Guid.NewGuid());
        UserId userB = new(Guid.NewGuid());
        await SeedMemberships(serverId, userA, userB);
        await AssertMembershipCount(serverId, expectedCount: 2);
        SocketSessionService.Bind("conn-a", new ClientId(Guid.NewGuid()), userA);
        SocketSessionService.Bind("conn-b", new ClientId(Guid.NewGuid()), userB);
        VoiceChannelId deletedChannelId = new(Guid.NewGuid());
        using var worker = CreateWorker();
        await worker.StartAsync(CancellationToken.None);
        try
        {
            await BroadcastChannel.Writer.WriteAsync(
                new ChannelDeletedBroadcastJob(
                    serverId,
                    deletedChannelId),
                CancellationToken.None);
            var (connections, payload) = await AssertEventuallyCall("channel.deleted");
            Assert.Contains("conn-a", connections);
            Assert.Contains("conn-b", connections);
            ChannelDeletedSocketDto dto = Assert.IsType<ChannelDeletedSocketDto>(payload);
            Assert.Equal(serverId.Value, dto.ServerId);
            Assert.Equal(deletedChannelId.Value, dto.ChannelId);
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task UserJoinedBroadcastExcludesJoinedUserAndDeliversToOtherMembers()
    {
        Gateway.Calls.Clear();
        ServerId serverId = new(Guid.NewGuid());
        UserId joinedUser = new(Guid.NewGuid());
        UserId otherUser = new(Guid.NewGuid());
        await SeedMemberships(serverId, joinedUser, otherUser);
        await AssertMembershipCount(serverId, expectedCount: 2);
        SocketSessionService.Bind("conn-joined", new ClientId(Guid.NewGuid()), joinedUser);
        SocketSessionService.Bind("conn-other", new ClientId(Guid.NewGuid()), otherUser);
        using var worker = CreateWorker();
        await worker.StartAsync(CancellationToken.None);
        try
        {
            await BroadcastChannel.Writer.WriteAsync(
                new UserJoinedServerBroadcastJob(
                    serverId,
                    new SimpleUserDto(joinedUser.Value, "alice")),
                CancellationToken.None);
            var (connections, payload) = await AssertEventuallyCall("server.member.joined");
            Assert.DoesNotContain("conn-joined", connections);
            Assert.Contains("conn-other", connections);
            ServerMemberJoinedSocketDto dto = Assert.IsType<ServerMemberJoinedSocketDto>(payload);
            Assert.Equal(serverId.Value, dto.ServerId);
            Assert.Equal(joinedUser.Value, dto.User.Id);
            Assert.Equal("alice", dto.User.Name);
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }
    }

    private ServerBroadcastWorker CreateWorker() =>
        new(
            BroadcastChannel,
            ScopeFactory,
            NullLogger<ServerBroadcastWorker>.Instance);

    private async Task<(IReadOnlyCollection<string> Connections, object? Payload)> AssertEventuallyCall(
        string expectedMethod,
        int timeoutMs = 5000)
    {
        int waited = 0;
        while (waited < timeoutMs)
        {
            var call = Gateway.Calls.FirstOrDefault(c => c.Method == expectedMethod);
            if (call != default)
                return (call.ConnectionIds, call.Payload);
            await Task.Delay(50);
            waited += 50;
        }

        string methods = Gateway.Calls.Count == 0
            ? "<none>"
            : string.Join(", ", Gateway.Calls.Select(c => c.Method));
        throw new Xunit.Sdk.XunitException(
            $"No socket call with method '{expectedMethod}' within {timeoutMs}ms. Captured methods: {methods}");
    }

    private async Task AssertMembershipCount(ServerId serverId, int expectedCount)
    {
        IReadOnlyList<UserId> page = await BatchReader.GetMemberUserIdsPageAsync(
            serverId,
            afterUserId: null,
            batchSize: 1000,
            cancellationToken: CancellationToken.None);
        Assert.Equal(expectedCount, page.Count);
    }

    private async Task SeedMemberships(ServerId serverId, params UserId[] users)
    {
        foreach (UserId userId in users)
        {
            var userEntity = new UserEntity
            {
                Id = userId,
                Name = $"u-{userId.Value:N}",
                Avatar = string.Empty
            };
            userEntity.Servers.Add(new UserServerMembershipEntity
            {
                UserId = userId,
                ServerId = serverId
            });
            Db.Users.Add(userEntity);
        }

        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
    }

    [Fact]
    public async Task UserLeavedBroadcastExcludesLeavedUserAndDeliversToOtherMembers()
    {
        Gateway.Calls.Clear();
        ServerId serverId = new(Guid.NewGuid());
        UserId leavedUser = new(Guid.NewGuid());
        UserId otherUser = new(Guid.NewGuid());
        await SeedMemberships(serverId, leavedUser, otherUser);
        await AssertMembershipCount(serverId, expectedCount: 2);
        SocketSessionService.Bind("conn-leaved", new ClientId(Guid.NewGuid()), leavedUser);
        SocketSessionService.Bind("conn-other", new ClientId(Guid.NewGuid()), otherUser);
        using var worker = CreateWorker();
        await worker.StartAsync(CancellationToken.None);
        try
        {
            await BroadcastChannel.Writer.WriteAsync(
                new UserLeftServerBroadcastJob(
                    serverId,
                    leavedUser),
                CancellationToken.None);
            var (connections, payload) = await AssertEventuallyCall("server.member.left");
            Assert.DoesNotContain("conn-leaved", connections);
            Assert.Contains("conn-other", connections);
            ServerMemberLeavedSocketDto dto = Assert.IsType<ServerMemberLeavedSocketDto>(payload);
            Assert.Equal(serverId.Value, dto.ServerId);
            Assert.Equal(leavedUser.Value, dto.UserId);
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }
    }

    protected override async ValueTask OnDisposingAsync()
    {
        Db.Users.RemoveRange(await Db.Users.ToListAsync());
        await Db.SaveChangesAsync();
        await base.OnDisposingAsync();
    }
}