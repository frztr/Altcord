using System.Threading.Channels;
using ApplicationLayer.Auth;
using ApplicationLayer.Chat.Send;
using ApplicationLayer.Socket.ChatMessageSentPublishing;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Socket.ChatMessagePublishing;

public sealed class ChatMessageSentNotificationPipelineIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private Channel<ChatMessageNotification> ChatMessageChannel => GetService<Channel<ChatMessageNotification>>();

    [Fact]
    public async Task SendMessageEnqueuesOneNotificationWithDialogueRecipients()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = "" });
        Db.Users.Add(new UserEntity { Id = peerId, Name = "peer", Avatar = "" });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<SendMessageResultDto> send = await Mediator.Send(
            new SendMessageCommand(dialogueId, "hello pipeline"),
            TestContext.Current.CancellationToken);
        Assert.True(send.IsSuccess);
        Assert.True(
            ChatMessageChannel.Reader.TryRead(out ChatMessageNotification? n),
            "После успешного SendMessage подписчик должен записать в channel.");
        Assert.NotNull(n);
        Assert.Equal(2, n!.RecipientUserIds.Count);
        Assert.Contains(actorId.Value, n.RecipientUserIds);
        Assert.Contains(peerId.Value, n.RecipientUserIds);
        Assert.Equal(dialogueId, n.Event.ChatId.Value);
        Assert.Equal("hello pipeline", n.Event.Text);
        Assert.Equal(actorId, n.Event.UserId);
    }

    [Fact]
    public async Task SendMessageDoesNotEnqueueWhenActorNotInChat()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId m1 = new(Guid.NewGuid());
        UserId m2 = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "a", Avatar = "" });
        Db.Users.Add(new UserEntity { Id = m1, Name = "m1", Avatar = "" });
        Db.Users.Add(new UserEntity { Id = m2, Name = "m2", Avatar = "" });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = m1, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = m2, DialogueId = dialogueId });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<SendMessageResultDto> send = await Mediator.Send(
            new SendMessageCommand(dialogueId, "x"),
            TestContext.Current.CancellationToken);
        Assert.True(send.IsFailure);
        Assert.False(ChatMessageChannel.Reader.TryRead(out _));
    }

    [Fact]
    public async Task SendMessageEnqueuesNotificationWithAllMembersForPublicTextChannel()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid channelId = Guid.NewGuid();
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = memberB, Name = "b", Avatar = string.Empty });
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = actorId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = memberA, ServerId = serverId },
            new UserServerMembershipEntity { UserId = memberB, ServerId = serverId });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = actorId,
            Name = "Guild",
            TextChannels =
            [
                new TextChannelEntity
                {
                    Id = channelId,
                    ServerId = serverId,
                    Name = "general",
                    IsPrivate = false
                }
            ]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<SendMessageResultDto> send = await Mediator.Send(
            new SendMessageCommand(channelId, "hello public"),
            TestContext.Current.CancellationToken);
        Assert.True(send.IsSuccess);
        Assert.True(
            ChatMessageChannel.Reader.TryRead(out ChatMessageNotification? n),
            "После успешного SendMessage подписчик должен записать в channel.");
        Assert.NotNull(n);
        Assert.Equal(3, n!.RecipientUserIds.Count);
        Assert.Contains(actorId.Value, n.RecipientUserIds);
        Assert.Contains(memberA.Value, n.RecipientUserIds);
        Assert.Contains(memberB.Value, n.RecipientUserIds);
        Assert.Equal(channelId, n.Event.ChatId.Value);
        Assert.Equal("hello public", n.Event.Text);
        Assert.Equal(actorId, n.Event.UserId);
    }

    [Fact]
    public async Task SendMessageEnqueuesNotificationForPrivateTextChannelToOwnerAndAllowedMemberOnly()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        UserId otherMemberId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid channelId = Guid.NewGuid();
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty },
            new UserEntity { Id = otherMemberId, Name = "other", Avatar = string.Empty });
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = actorId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = otherMemberId, ServerId = serverId });
        TextChannelEntity channel = new()
        {
            Id = channelId,
            ServerId = serverId,
            Name = "staff",
            IsPrivate = true
        };
        channel.AllowedUsers.Add(new TextChannelAllowedUserEntity
        {
            TextChannelId = channelId,
            UserId = actorId
        });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild",
            TextChannels = [channel]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<SendMessageResultDto> send = await Mediator.Send(
            new SendMessageCommand(channelId, "hello private"),
            TestContext.Current.CancellationToken);
        Assert.True(send.IsSuccess);
        Assert.True(
            ChatMessageChannel.Reader.TryRead(out ChatMessageNotification? n),
            "После успешного SendMessage подписчик должен записать в channel.");
        Assert.NotNull(n);
        Assert.Equal(2, n!.RecipientUserIds.Count);
        Assert.Contains(actorId.Value, n.RecipientUserIds);
        Assert.Contains(ownerId.Value, n.RecipientUserIds);
        Assert.DoesNotContain(otherMemberId.Value, n.RecipientUserIds);
        Assert.Equal(channelId, n.Event.ChatId.Value);
        Assert.Equal("hello private", n.Event.Text);
        Assert.Equal(actorId, n.Event.UserId);
    }
}