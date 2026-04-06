using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services.ChannelManagement;
using Domain.Services.VoiceChannelConnection;
using Domain.Utils;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.ChannelManagementService;

public class ChannelManagementServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper, fixture)
{
    [Inject] private Mock<ITextChannelRepository> TextChannelRepository { get; set; } = null!;

    [Inject] private Mock<IVoiceChannelRepository> VoiceChannelRepository { get; set; } = null!;

    [Inject]
    private Domain.Services.ChannelManagement.ChannelManagementService ChannelManagementService { get; set; } = null!;

    [Inject] private Mock<IUserRepository> UserRepository { get; set; } = null!;
    [Inject] private Mock<IClientRepository> ClientRepository { get; set; } = null!;

    [Inject]
    private Domain.Services.VoiceChannelConnection.VoiceChannelConnectionService VoiceChannelConnectionService
    {
        get;
        set;
    } = null!;

    [Inject] private Mock<IServerRepository> ServerRepository { get; set; } = null!;

    [Fact]
    public void CreateTextChannelSuccess()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: [serverId]
        ).Value;

        Server server = Server.Create(
            serverId,
            user.Id,
            "serverName"
        ).Value;


        TextChannelRepository
            .Setup(x => x.GetNextId())
            .Returns(() => new TextChannelId(Guid.NewGuid()));

        VoiceChannelRepository
            .Setup(x => x.GetNextId())
            .Returns(() => new VoiceChannelId(Guid.NewGuid()));

        ServerRepository.Setup(x => x.GetById(serverId))
            .Returns(() => server);

        TextChannel textChannel = ChannelManagementService.CreateTextChannel(
            user,
            server,
            "textChannel1"
        ).Value;
        Assert.Equal("textChannel1", textChannel.Name);
        Assert.Equal(server.Id, textChannel.ServerId);
        Assert.Contains(textChannel.Id, server.TextChannels);

        VoiceChannel voiceChannel = ChannelManagementService.CreateVoiceChannel(
            user,
            server,
            "voiceChannel1"
        ).Value;
        Assert.Equal("voiceChannel1", voiceChannel.Name);
        Assert.Equal(server.Id, voiceChannel.ServerId);
        Assert.Contains(voiceChannel.Id, server.VoiceChannels);

        ChannelManagementService.DeleteTextChannel(
            new DeleteTextChannelContext(
                server,
                textChannel,
                user)
        );
        ChannelManagementService.DeleteVoiceChannel(
            new DeleteVoiceChannelContext(
                server, voiceChannel, user, new List<Client>()
            )
        );
        Assert.DoesNotContain(textChannel.Id, server.TextChannels);
        Assert.DoesNotContain(voiceChannel.Id, server.VoiceChannels);
    }

    [Fact]
    public void ChannelAddRemoveMemberFailUserNotServerMember()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        ServerId serverId = new ServerId(Guid.NewGuid());
        User owner = User.Create(
            new UserId(Guid.NewGuid()),
            "owner",
            servers: [serverId]
        ).Value;
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            owner.Id,
            "serverName"
        ).Value;

        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            server.Id,
            allowedUsers: new List<UserId>() { }
        ).Value;

        ServerRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);
        Result addMemberToChannel = ChannelManagementService.AddMemberToChannel(owner, channel, user);

        Assert.True(addMemberToChannel.IsFailure);
        Assert.Equal("Пользователь не находится на данном сервере.", addMemberToChannel.Error);
        Result removeMemberFromChannel = ChannelManagementService.RemoveMemberFromChannel(owner, channel, user);
        Assert.True(removeMemberFromChannel.IsFailure);
        Assert.Equal("Пользователь не находится на данном сервере.", removeMemberFromChannel.Error);
    }

    [Fact]
    public void ChannelAddMemberFailUserCannotManageChannels()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;

        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        User commonUser = User.Create(
            new UserId(Guid.NewGuid()),
            "commonUser",
            servers: [server.Id]
        ).Value;

        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            server.Id,
            allowedUsers: []
        ).Value;
        ServerRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);
        Result addMemberToChannelResult = ChannelManagementService.AddMemberToChannel(commonUser, channel, user);

        Assert.True(addMemberToChannelResult.IsFailure);
        Assert.Equal("Пользователь не может управлять каналами на данном сервере.", addMemberToChannelResult.Error);
        Result removeMemberFromChannel = ChannelManagementService.RemoveMemberFromChannel(commonUser, channel, user);
        Assert.True(removeMemberFromChannel.IsFailure);
        Assert.Equal("Пользователь не может управлять каналами на данном сервере.", removeMemberFromChannel.Error);
    }

    [Fact]
    public void ChannelAddRemoveMemberSuccess()
    {
        var serverId = new ServerId(Guid.NewGuid());
        User owner = User.Create(
            new UserId(Guid.NewGuid()),
            "owner",
            servers: [serverId]
        ).Value;

        Server server = Server.Create(
            serverId,
            owner.Id,
            "serverName"
        ).Value;

        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: [server.Id]
        ).Value;

        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            server.Id,
            isPrivate: true,
            allowedUsers: new List<UserId>() { }
        ).Value;
        ServerRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        ChannelManagementService.AddMemberToChannel(owner, channel, user);
        Assert.Contains(user.Id, channel.AllowedUsers);
        ChannelManagementService.RemoveMemberFromChannel(owner, channel, user);
        Assert.DoesNotContain(user.Id, channel.AllowedUsers);
    }

    [Fact]
    public void DeleteVoiceChannelWithConnectedClientSuccess()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        User owner = User.Create(
            new UserId(Guid.NewGuid()),
            "owner",
            servers: [serverId]
        ).Value;
        Server server = Server.Create(
            serverId,
            owner.Id,
            "serverName"
        ).Value;
        VoiceChannelRepository
            .Setup(x => x.GetNextId())
            .Returns(() => new VoiceChannelId(Guid.NewGuid()));
        ServerRepository
            .Setup(x => x.GetById(serverId))
            .Returns(() => server);
        VoiceChannel voiceChannel = ChannelManagementService.CreateVoiceChannel(
            owner,
            server,
            "voiceWithClient"
        ).Value;
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            owner.Id
        ).Value;
        UserRepository
            .Setup(x => x.GetById(owner.Id))
            .Returns(() => owner);
        ClientRepository
            .Setup(x => x.GetById(client.Id))
            .Returns(() => client);
        Result connectResult = VoiceChannelConnectionService.Connect(
            new VoiceChannelConnectionContext(server, voiceChannel, client));
        Assert.True(connectResult.IsSuccess);
        Assert.NotNull(client.VoiceChatId);
        Assert.Equal(voiceChannel.Id.Value, client.VoiceChatId.Value);
        Assert.Contains(client.Id, voiceChannel.Clients.Select(c => c.ClientId));
        Result<DeleteVoiceChannelResult> deleteResult = ChannelManagementService.DeleteVoiceChannel(
            new DeleteVoiceChannelContext(server, voiceChannel, owner, [client]));
        Assert.True(deleteResult.IsSuccess);
        Assert.Single(deleteResult.Value.DisconnectedClients);
        Assert.Same(client, deleteResult.Value.DisconnectedClients[0]);
        Assert.Null(client.VoiceChatId);
        Assert.DoesNotContain(voiceChannel.Id, server.VoiceChannels);
    }
}