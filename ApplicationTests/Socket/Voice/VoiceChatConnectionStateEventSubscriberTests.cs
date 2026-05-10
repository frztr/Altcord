using System.Threading.Channels;
using ApplicationLayer.Auth;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Voice;
using Domain;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Events.VoiceChannel;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Socket.Voice;

public sealed class VoiceChatConnectionStateEventSubscriberIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private ISocketSessionService SocketSession => GetService<ISocketSessionService>();
    private CapturingSocketPushGateway Gateway => GetService<CapturingSocketPushGateway>();
    
    private ISubscriber<VoiceChatConnectionStateEvent> VoiceChatConnectionStateEventSubscriber =>
        GetService<ISubscriber<VoiceChatConnectionStateEvent>>();
    private Channel<VoiceChatConnectionStateNotification> VoiceChannel =>
        GetService<Channel<VoiceChatConnectionStateNotification>>();
    
    [Fact]
    public async Task SubscriberEnqueuesVoiceMemberConnectedNotificationsByRecipientBatches()
    {
        UserId actorUserId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberB = new(Guid.NewGuid());
        UserId memberC = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid voiceChannelId = Guid.NewGuid();
        ClientId actorClientId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorUserId, Name = "alice", Avatar = string.Empty },
            new UserEntity { Id = memberB, Name = "bob", Avatar = string.Empty },
            new UserEntity { Id = memberC, Name = "carol", Avatar = string.Empty });
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = actorUserId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = memberB, ServerId = serverId },
            new UserServerMembershipEntity { UserId = memberC, ServerId = serverId });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = actorUserId,
            Name = "Guild",
            VoiceChannels =
            [
                new VoiceChannelEntity
                {
                    Id = voiceChannelId,
                    ServerId = serverId,
                    Name = "Lobby",
                    IsPrivate = false,
                    Server = null!
                }
            ]
        });
        Db.Clients.Add(new ClientEntity
        {
            Id = actorClientId,
            UserId = actorUserId,
            CurrentVoiceChatKind = VoiceChatKindEntity.None,
            CurrentVoiceChatId = null
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        await VoiceChatConnectionStateEventSubscriber.Handle(new VoiceChatConnectionStateEvent(
            new VoiceChannelId(voiceChannelId),
            actorClientId,
            VoiceChatConnectionState.CONNECTED));
        Assert.True(VoiceChannel.Reader.TryRead(out VoiceChatConnectionStateNotification? n));
        Assert.NotNull(n);
        Assert.Equal("voice.member.connected", n!.HubMethod);
        Assert.Contains(actorUserId, n.RecipientUserIds);
        Assert.Contains(memberB, n.RecipientUserIds);
        Assert.Contains(memberC, n.RecipientUserIds);
        Assert.Equal(voiceChannelId, n.Payload.VoiceChatId);
        Assert.Equal(actorClientId.Value, n.Payload.ClientId);
        Assert.Equal(actorUserId.Value, n.Payload.User.Id);
        Assert.Equal("alice", n.Payload.User.Name);
        Assert.Equal(nameof(VoiceChatConnectionState.CONNECTED), n.Payload.State);
        Assert.False(VoiceChannel.Reader.TryRead(out _));
    }
}