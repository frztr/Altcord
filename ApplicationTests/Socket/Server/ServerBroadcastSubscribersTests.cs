using System.Threading.Channels;
using ApplicationLayer.DTO;
using ApplicationLayer.Socket.Server.BroadcastJob;
using Domain;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Events.TextChannel;
using Domain.Events.User;
using Domain.Repositories;
using Testing.Fixtures;

namespace ApplicationTests.Socket.Server;

public sealed class ServerBroadcastSubscribersTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private Channel<ServerBroadcastJob> Channel => GetService<Channel<ServerBroadcastJob>>();

    private ISubscriber<ChannelCreatedEvent> ChannelCreatedEventSubscriber =>
        GetService<ISubscriber<ChannelCreatedEvent>>();

    private ISubscriber<ChannelDeletedEvent> ChannelDeletedEventSubscriber =>
        GetService<ISubscriber<ChannelDeletedEvent>>();

    private ISubscriber<UserJoinedServerEvent> UserJoinedServerEventSubscriber =>
        GetService<ISubscriber<UserJoinedServerEvent>>();

    private ISubscriber<UserLeftServerEvent> UserLeftServerEventSubscriber =>
        GetService<ISubscriber<UserLeftServerEvent>>();

    private IUserRepository UserRepository => GetService<IUserRepository>();

    [Fact]
    public async Task ChannelCreatedSubscriberWritesChannelCreatedJob()
    {
        ServerId serverId = new(Guid.NewGuid());
        TextChannelId channelId = new(Guid.NewGuid());
        var ev = new ChannelCreatedEvent(
            serverId,
            channelId,
            "general",
            false,
            ChannelCreatedEventChannelType.Textchannel);
        await ChannelCreatedEventSubscriber.Handle(ev);
        Assert.True(Channel.Reader.TryRead(out ServerBroadcastJob? job));
        ChannelCreatedBroadcastJob created = Assert.IsType<ChannelCreatedBroadcastJob>(job);
        Assert.Equal(serverId, created.ServerId);
        Assert.Equal(channelId, created.ChannelId);
        Assert.Equal("general", created.Name);
        Assert.False(created.IsPrivate);
        Assert.Equal("textchannel", created.ChannelType);
    }

    [Fact]
    public async Task ChannelDeletedSubscriberWritesChannelDeletedJob()
    {
        ServerId serverId = new(Guid.NewGuid());
        VoiceChannelId channelId = new(Guid.NewGuid());
        var ev = new ChannelDeletedEvent(channelId, serverId);
        await ChannelDeletedEventSubscriber.Handle(ev);
        Assert.True(Channel.Reader.TryRead(out ServerBroadcastJob? job));
        ChannelDeletedBroadcastJob deleted = Assert.IsType<ChannelDeletedBroadcastJob>(job);
        Assert.Equal(serverId, deleted.ServerId);
        Assert.Equal(channelId, deleted.ChannelId);
    }

    [Fact]
    public async Task UserJoinedSubscriberWritesUserJoinedJobWithSimpleUserDto()
    {
        UserId userId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        User user = User.Create(userId, "alice").Value;
        UserRepository.Add(user);
        await UserJoinedServerEventSubscriber.Handle(new UserJoinedServerEvent(userId, serverId));
        Assert.True(Channel.Reader.TryRead(out ServerBroadcastJob? job));
        UserJoinedServerBroadcastJob joined = Assert.IsType<UserJoinedServerBroadcastJob>(job);
        Assert.Equal(serverId, joined.ServerId);
        Assert.Equal(new SimpleUserDto(userId.Value, "alice"), joined.JoinedUser);
    }

    [Fact]
    public async Task UserLeftSubscriberWritesUserLeftJobWithSimpleUserDto()
    {
        UserId userId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        User user = User.Create(userId, "bob").Value;
        UserRepository.Add(user);
        await UserLeftServerEventSubscriber.Handle(new UserLeftServerEvent(userId, serverId));
        Assert.True(Channel.Reader.TryRead(out ServerBroadcastJob? job));
        UserLeftServerBroadcastJob left = Assert.IsType<UserLeftServerBroadcastJob>(job);
        Assert.Equal(serverId, left.ServerId);
        Assert.Equal(userId, left.LeftUser);
    }
}