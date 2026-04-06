using ApplicationLayer.Auth;
using ApplicationLayer.Server.Create;
using ApplicationLayer.Server.Delete;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Testing.Fixtures;

namespace ApplicationTests.Servers;

public sealed class DeleteServerCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private IServerRepository ServerRepository => GetService<IServerRepository>();
    private ITextChannelRepository TextChannelRepository => GetService<ITextChannelRepository>();
    private IVoiceChannelRepository VoiceChannelRepository => GetService<IVoiceChannelRepository>();
    private IClientRepository ClientRepository => GetService<IClientRepository>();
    
    [Fact]
    public async Task MediatorDeletesServerWhenUserIsOwner()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedServerDto> createResult = await Mediator.Send(
            new CreateServerCommand("Guild"),
            TestContext.Current.CancellationToken);
        Assert.True(createResult.IsSuccess);
        ServerId serverId = new(createResult.Value.Id);
        Result deleteResult = await Mediator.Send(
            new DeleteServerCommand(createResult.Value.Id),
            TestContext.Current.CancellationToken);
        Assert.True(deleteResult.IsSuccess);
        IServerRepository serverRepo = GetService<IServerRepository>();
        Assert.Null(serverRepo.FindById(serverId));
        IUserRepository userRepo = GetService<IUserRepository>();
        User? user = userRepo.FindById(userId);
        Assert.NotNull(user);
    }
    [Fact]
    public async Task MediatorReturnsFailureWhenUserIsNotOwner()
    {
        UserId currentUserId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerUserId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = currentUserId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = ownerUserId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity { Id = serverId, OwnerUserId = ownerUserId, Name = "Guild" });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteServerCommand(serverId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Сервер может удалить только владелец сервера.", result.Error);
        Assert.NotNull(GetService<IServerRepository>().FindById(serverId));
    }
    [Fact]
    public async Task MediatorThrowsWhenServerNotFound()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new DeleteServerCommand(Guid.NewGuid()), TestContext.Current.CancellationToken));
    }
    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new DeleteServerCommand(Guid.NewGuid()), TestContext.Current.CancellationToken));
    }
    [Fact]
    public async Task MediatorDeletesServerTextAndVoiceChannelsAndDisconnectsAllVoiceClients()
    {
        UserId ownerId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberAId = new(Guid.NewGuid());
        UserId memberBId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid textChannelId = Guid.NewGuid();
        Guid voiceChannelId = Guid.NewGuid();
        ClientId clientAId = new(Guid.NewGuid());
        ClientId clientBId = new(Guid.NewGuid());
        var server = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild With Channels"
        };
        var textChannel = new TextChannelEntity
        {
            Id = textChannelId,
            ServerId = serverId,
            Name = "general",
            IsPrivate = false,
            Server = server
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
            ClientId = clientAId,
            UserId = memberAId
        });
        voiceChannel.ActiveClients.Add(new VoiceChannelClientEntity
        {
            VoiceChannelId = voiceChannelId,
            ClientId = clientBId,
            UserId = memberBId
        });
        var ownerUser = new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty };
        ownerUser.Servers.Add(new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId });
        var memberAUser = new UserEntity { Id = memberAId, Name = "memberA", Avatar = string.Empty };
        memberAUser.Servers.Add(new UserServerMembershipEntity { UserId = memberAId, ServerId = serverId });
        var memberBUser = new UserEntity { Id = memberBId, Name = "memberB", Avatar = string.Empty };
        memberBUser.Servers.Add(new UserServerMembershipEntity { UserId = memberBId, ServerId = serverId });
        Db.Users.Add(ownerUser);
        Db.Users.Add(memberAUser);
        Db.Users.Add(memberBUser);
        Db.Clients.Add(new ClientEntity
        {
            Id = clientAId,
            UserId = memberAId,
            CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
            CurrentVoiceChatId = voiceChannelId
        });
        Db.Clients.Add(new ClientEntity
        {
            Id = clientBId,
            UserId = memberBId,
            CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
            CurrentVoiceChatId = voiceChannelId
        });
        server.TextChannels.Add(textChannel);
        server.VoiceChannels.Add(voiceChannel);
        Db.Servers.Add(server);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result deleteResult = await Mediator.Send(
            new DeleteServerCommand(serverId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(deleteResult.IsSuccess);
        Assert.Null(ServerRepository.FindById(serverId));
        Assert.Null(TextChannelRepository.FindById(new TextChannelId(textChannelId)));
        Assert.Null(VoiceChannelRepository.FindById(new VoiceChannelId(voiceChannelId)));
        Client? clientA = ClientRepository.FindById(clientAId);
        Client? clientB = ClientRepository.FindById(clientBId);
        Assert.NotNull(clientA);
        Assert.NotNull(clientB);
        Assert.Null(clientA!.VoiceChatId);
        Assert.Null(clientB!.VoiceChatId);
        Assert.False(await Db.TextChannels.AnyAsync(t => t.Id == textChannelId));
        Assert.False(await Db.VoiceChannels.AnyAsync(v => v.Id == voiceChannelId));
        Assert.False(await Db.Set<VoiceChannelClientEntity>()
            .AnyAsync(c => c.VoiceChannelId == voiceChannelId));
    }
}