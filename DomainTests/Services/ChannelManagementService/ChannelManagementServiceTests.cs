using Domain;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services.ChannelManagement;
using Domain.Utils;
using DomainTests;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

public class ChannelManagementServiceTests : TestBedWithDI<TestFixture>
{
    [Inject] public Mock<ITextChannelRepository> TextChannelRepository { get; set; } = null!;

    [Inject] public Mock<IVoiceChannelRepository> VoiceChannelRepository { get; set; } = null!;

    [Inject] public ChannelManagementService ChannelManagementService { get; set; } = null!;


    [Inject] public Mock<IServerRepository> ServerRepository { get; set; } = null!;

    public ChannelManagementServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture) : base(
        testOutputHelper, fixture)
    {
        DomainEventPublisher.Init(
            new ServiceCollection()
                .BuildServiceProvider()
        );
    }

    [Fact]
    public void CreateTextChannelSuccess()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: new List<ServerId>()
            {
                serverId
            }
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
            user,
            textChannel
        );
        ChannelManagementService.DeleteVoiceChannel(
            user,
            voiceChannel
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
            servers: new List<ServerId>() { serverId }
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
            servers: new List<ServerId>() { server.Id }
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
            servers: new List<ServerId>() { serverId }
        ).Value;

        Server server = Server.Create(
            serverId,
            owner.Id,
            "serverName"
        ).Value;

        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: new List<ServerId>() { server.Id }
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
}