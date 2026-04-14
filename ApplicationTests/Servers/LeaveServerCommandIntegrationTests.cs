using ApplicationLayer.Auth;
using ApplicationLayer.Server.Leave;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Testing.Fixtures;

namespace ApplicationTests.Servers;

public sealed class LeaveServerCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private IUserRepository UserRepo => GetService<IUserRepository>();

    [Fact]
    public async Task MediatorLeavesServerWhenUserIsMemberAndNotOwner()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        });
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = actorId, ServerId = serverId });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new LeaveServerCommand(serverId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        bool hasMembership = await Db.Set<UserServerMembershipEntity>()
            .AnyAsync(x => x.UserId == actorId && x.ServerId == serverId);
        Assert.False(hasMembership);
        User? actor = UserRepo.FindById(actorId);
        Assert.NotNull(actor);
        Assert.DoesNotContain(serverId, actor!.Servers);
    }

    [Fact]
    public async Task MediatorLeavesServerAndDisconnectsOnlyActorVoiceClients()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        UserId otherMemberId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid voiceChannelId = Guid.NewGuid();
        ClientId actorClientId = new(Guid.NewGuid());
        ClientId otherClientId = new(Guid.NewGuid());
        var ownerUser = new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty };
        ownerUser.Servers.Add(new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId });
        var actorUser = new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty };
        actorUser.Servers.Add(new UserServerMembershipEntity { UserId = actorId, ServerId = serverId });
        var otherUser = new UserEntity { Id = otherMemberId, Name = "other", Avatar = string.Empty };
        otherUser.Servers.Add(new UserServerMembershipEntity { UserId = otherMemberId, ServerId = serverId });
        var server = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        };
        var voiceChannel = new VoiceChannelEntity
        {
            Id = voiceChannelId,
            ServerId = serverId,
            Name = "lounge",
            IsPrivate = false,
            Server = server
        };
        voiceChannel.ActiveClients.Add(new VoiceChannelClientEntity
        {
            VoiceChannelId = voiceChannelId,
            ClientId = actorClientId,
            UserId = actorId
        });
        voiceChannel.ActiveClients.Add(new VoiceChannelClientEntity
        {
            VoiceChannelId = voiceChannelId,
            ClientId = otherClientId,
            UserId = otherMemberId
        });
        Db.Users.AddRange(ownerUser, actorUser, otherUser);
        Db.Clients.AddRange(
            new ClientEntity
            {
                Id = actorClientId,
                UserId = actorId,
                CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
                CurrentVoiceChatId = voiceChannelId
            },
            new ClientEntity
            {
                Id = otherClientId,
                UserId = otherMemberId,
                CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
                CurrentVoiceChatId = voiceChannelId
            });
        server.VoiceChannels.Add(voiceChannel);
        Db.Servers.Add(server);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new LeaveServerCommand(serverId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        bool actorStillMember = await Db.Set<UserServerMembershipEntity>()
            .AnyAsync(x => x.UserId == actorId && x.ServerId == serverId);
        Assert.False(actorStillMember);
        bool ownerStillMember = await Db.Set<UserServerMembershipEntity>()
            .AnyAsync(x => x.UserId == ownerId && x.ServerId == serverId);
        bool otherStillMember = await Db.Set<UserServerMembershipEntity>()
            .AnyAsync(x => x.UserId == otherMemberId && x.ServerId == serverId);
        Assert.True(ownerStillMember);
        Assert.True(otherStillMember);
        ClientEntity actorClient = await Db.Clients.SingleAsync(x => x.Id == actorClientId);
        Assert.Null(actorClient.CurrentVoiceChatId);
        Assert.Equal(VoiceChatKindEntity.None, actorClient.CurrentVoiceChatKind);
        ClientEntity otherClient = await Db.Clients.SingleAsync(x => x.Id == otherClientId);
        Assert.Equal(voiceChannelId, otherClient.CurrentVoiceChatId);
        Assert.Equal(VoiceChatKindEntity.VoiceChannel, otherClient.CurrentVoiceChatKind);
        bool actorStillActive = await Db.Set<VoiceChannelClientEntity>()
            .AnyAsync(x => x.VoiceChannelId == voiceChannelId && x.ClientId == actorClientId);
        bool otherStillActive = await Db.Set<VoiceChannelClientEntity>()
            .AnyAsync(x => x.VoiceChannelId == voiceChannelId && x.ClientId == otherClientId);
        Assert.False(actorStillActive);
        Assert.True(otherStillActive);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenActorIsNotServerMember()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        });
        Db.Set<UserServerMembershipEntity>().Add(
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new LeaveServerCommand(serverId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не является членом сервера.", result.Error);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenOwnerTriesToLeaveOwnServer()
    {
        UserId ownerId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        });
        Db.Set<UserServerMembershipEntity>().Add(
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new LeaveServerCommand(serverId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Владелец сервера не может покинуть сервер.", result.Error);
    }

    [Fact]
    public async Task MediatorThrowsWhenServerNotFound()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(
                new LeaveServerCommand(Guid.NewGuid()),
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(
                new LeaveServerCommand(Guid.NewGuid()),
                TestContext.Current.CancellationToken));
    }
}