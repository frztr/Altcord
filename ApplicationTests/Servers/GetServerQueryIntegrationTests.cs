using ApplicationLayer.Auth;
using ApplicationLayer.Server.Get;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Servers;

public sealed class GetServerQueryIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorReturnsServerWithChannelsAndVisibleVoiceClients()
    {
        UserId ownerId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId clientUserId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid textChannelId = Guid.NewGuid();
        Guid voicePublicId = Guid.NewGuid();
        Guid voicePrivateAllowedId = Guid.NewGuid();
        Guid voicePrivateDeniedId = Guid.NewGuid();
        ClientId publicClientId = new(Guid.NewGuid());
        ClientId privateAllowedClientId = new(Guid.NewGuid());
        ClientId privateDeniedClientId = new(Guid.NewGuid());
        var owner = new UserEntity { Id = ownerId, Name = "owner", Avatar = "owner.png" };
        owner.Servers.Add(new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId });
        var clientUser = new UserEntity { Id = clientUserId, Name = "client", Avatar = "client.png" };
        clientUser.Servers.Add(new UserServerMembershipEntity { UserId = clientUserId, ServerId = serverId });
        var server = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        };
        var text = new TextChannelEntity
        {
            Id = textChannelId,
            Name = "general",
            IsPrivate = false,
            ServerId = serverId,
            Server = server
        };
        var voicePublic = new VoiceChannelEntity
        {
            Id = voicePublicId,
            Name = "public-voice",
            IsPrivate = false,
            ServerId = serverId,
            Server = server
        };
        voicePublic.ActiveClients.Add(new VoiceChannelClientEntity
        {
            VoiceChannelId = voicePublicId,
            ClientId = publicClientId,
            UserId = clientUserId
        });
        var voicePrivateAllowed = new VoiceChannelEntity
        {
            Id = voicePrivateAllowedId,
            Name = "private-allowed",
            IsPrivate = true,
            ServerId = serverId,
            Server = server
        };
        voicePrivateAllowed.ActiveClients.Add(new VoiceChannelClientEntity
        {
            VoiceChannelId = voicePrivateAllowedId,
            ClientId = privateAllowedClientId,
            UserId = clientUserId
        });
        var voicePrivateDenied = new VoiceChannelEntity
        {
            Id = voicePrivateDeniedId,
            Name = "private-denied",
            IsPrivate = true,
            ServerId = serverId,
            Server = server
        };
        voicePrivateDenied.ActiveClients.Add(new VoiceChannelClientEntity
        {
            VoiceChannelId = voicePrivateDeniedId,
            ClientId = privateDeniedClientId,
            UserId = clientUserId
        });
        Db.Users.Add(owner);
        Db.Users.Add(clientUser);
        Db.Clients.Add(new ClientEntity
        {
            Id = publicClientId,
            UserId = clientUserId,
            CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
            CurrentVoiceChatId = voicePublicId
        });
        Db.Clients.Add(new ClientEntity
        {
            Id = privateAllowedClientId,
            UserId = clientUserId,
            CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
            CurrentVoiceChatId = voicePrivateAllowedId
        });
        Db.Clients.Add(new ClientEntity
        {
            Id = privateDeniedClientId,
            UserId = clientUserId,
            CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
            CurrentVoiceChatId = voicePrivateDeniedId
        });
        server.TextChannels.Add(text);
        server.VoiceChannels.Add(voicePublic);
        server.VoiceChannels.Add(voicePrivateAllowed);
        server.VoiceChannels.Add(voicePrivateDenied);
        Db.Servers.Add(server);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<ServerDetailsDto> result = await Mediator.Send(
            new GetServerQuery(serverId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        ServerDetailsDto dto = result.Value;
        Assert.Equal(serverId.Value, dto.Id);
        Assert.Equal("Guild", dto.Name);
        Assert.Single(dto.TextChannels);
        Assert.Equal(3, dto.VoiceChannels.Count);
        VoiceChannelDetailsDto publicDto = dto.VoiceChannels.Single(x => x.Id == voicePublicId);
        Assert.Single(publicDto.ActiveClients);
        Assert.Equal(clientUserId.Value, publicDto.ActiveClients[0].UserId);
        Assert.Equal("client", publicDto.ActiveClients[0].Name);
        Assert.Equal("client.png", publicDto.ActiveClients[0].Avatar);
        VoiceChannelDetailsDto privateAllowedDto = dto.VoiceChannels.Single(x => x.Id == voicePrivateAllowedId);
        Assert.Single(privateAllowedDto.ActiveClients);
        VoiceChannelDetailsDto privateDeniedDto = dto.VoiceChannels.Single(x => x.Id == voicePrivateDeniedId);
        Assert.Single(privateDeniedDto.ActiveClients);
    }

    [Fact]
    public async Task MediatorHidesClientsInPrivateVoiceChannelForNonOwnerWithoutAllow()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        UserId clientUserId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid voicePrivateDeniedId = Guid.NewGuid();
        ClientId privateDeniedClientId = new(Guid.NewGuid());
        var owner = new UserEntity { Id = ownerId, Name = "owner", Avatar = "owner.png" };
        owner.Servers.Add(new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId });
        var actor = new UserEntity { Id = actorId, Name = "actor", Avatar = "actor.png" };
        actor.Servers.Add(new UserServerMembershipEntity { UserId = actorId, ServerId = serverId });
        var clientUser = new UserEntity { Id = clientUserId, Name = "client", Avatar = "client.png" };
        clientUser.Servers.Add(new UserServerMembershipEntity { UserId = clientUserId, ServerId = serverId });
        var server = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        };
        var voicePrivateDenied = new VoiceChannelEntity
        {
            Id = voicePrivateDeniedId,
            Name = "private-denied",
            IsPrivate = true,
            ServerId = serverId,
            Server = server
        };
        voicePrivateDenied.ActiveClients.Add(new VoiceChannelClientEntity
        {
            VoiceChannelId = voicePrivateDeniedId,
            ClientId = privateDeniedClientId,
            UserId = clientUserId
        });
        Db.Users.Add(owner);
        Db.Users.Add(actor);
        Db.Users.Add(clientUser);
        Db.Clients.Add(new ClientEntity
        {
            Id = privateDeniedClientId,
            UserId = clientUserId,
            CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
            CurrentVoiceChatId = voicePrivateDeniedId
        });
        server.VoiceChannels.Add(voicePrivateDenied);
        Db.Servers.Add(server);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<ServerDetailsDto> result = await Mediator.Send(
            new GetServerQuery(serverId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        VoiceChannelDetailsDto privateDeniedDto = result.Value.VoiceChannels
            .Single(x => x.Id == voicePrivateDeniedId);
        Assert.Empty(privateDeniedDto.ActiveClients);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenUserIsNotOnServer()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<ServerDetailsDto> result = await Mediator.Send(
            new GetServerQuery(serverId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не находится на данном сервере.", result.Error);
    }

    [Fact]
    public async Task MediatorThrowsWhenServerNotFound()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new GetServerQuery(Guid.NewGuid()), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new GetServerQuery(Guid.NewGuid()), TestContext.Current.CancellationToken));
    }
}