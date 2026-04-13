using System.Threading.Channels;
using ApplicationLayer.Auth;
using ApplicationLayer.Chat.Delete;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.ChatMessageSentPublishing;
using ApplicationTests.Socket;
using Domain.Aggregates.Client;
using Domain.Aggregates.Message;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Events.Message;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Infrastructure.Socket.Chat;
using Microsoft.Extensions.Logging.Abstractions;
using Testing.Fixtures;

namespace ApplicationTests.Chat;

public sealed class MessageDeletedNotificationIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private CapturingSocketPushGateway Gateway => GetService<CapturingSocketPushGateway>();
    private ISocketSessionService SocketSessions => GetService<ISocketSessionService>();

    private Channel<ChatMessageDeletedNotification> DeletedChannel =>
        GetService<Channel<ChatMessageDeletedNotification>>();

    [Fact]
    public async Task DeleteMessageInDialoguePushesChatMessageDeletedToAllMemberConnections()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        MessageId messageId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = peerId, Name = "peer", Avatar = string.Empty });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId });
        Db.Messages.Add(new MessageEntity
        {
            Id = messageId,
            FromUserId = actorId,
            Kind = MessageKindEntity.Text,
            Text = "hi",
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = false,
            ChatRef = new ChatRefEntity { ChatId = dialogueId, ChatKind = ChatKindEntity.Dialogue }
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSessions.Bind("conn-actor", new ClientId(Guid.NewGuid()), actorId);
        SocketSessions.Bind("conn-peer", new ClientId(Guid.NewGuid()), peerId);
        Gateway.Calls.Clear();
        using ChatMessageDeletedDispatchWorker worker = CreateDeleteWorker();
        await worker.StartAsync(TestContext.Current.CancellationToken);
        try
        {
            Result result = await Mediator.Send(
                new DeleteMessageCommand(messageId.Value),
                TestContext.Current.CancellationToken);
            Assert.True(result.IsSuccess);
            (IReadOnlyCollection<string> connectionIds, object? payload) =
                await AssertEventuallyDeletedCallAsync();
            Assert.Contains("conn-actor", connectionIds);
            Assert.Contains("conn-peer", connectionIds);
            AssertDeletedPayload(payload, messageId.Value, dialogueId);
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task DeleteMessageInPublicChannelPushesToAllServerMemberConnections()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid channelId = Guid.NewGuid();
        MessageId messageId = new(Guid.NewGuid());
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
        Db.Messages.Add(new MessageEntity
        {
            Id = messageId,
            FromUserId = actorId,
            Kind = MessageKindEntity.Text,
            Text = "channel msg",
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = false,
            ChatRef = new ChatRefEntity { ChatId = channelId, ChatKind = ChatKindEntity.TextChannel }
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSessions.Bind("conn-0", new ClientId(Guid.NewGuid()), actorId);
        SocketSessions.Bind("conn-1", new ClientId(Guid.NewGuid()), memberA);
        SocketSessions.Bind("conn-2", new ClientId(Guid.NewGuid()), memberB);
        Gateway.Calls.Clear();
        using ChatMessageDeletedDispatchWorker worker = CreateDeleteWorker();
        await worker.StartAsync(TestContext.Current.CancellationToken);
        try
        {
            Result result = await Mediator.Send(
                new DeleteMessageCommand(messageId.Value),
                TestContext.Current.CancellationToken);
            Assert.True(result.IsSuccess);
            (IReadOnlyCollection<string> connectionIds, object? payload) =
                await AssertEventuallyDeletedCallAsync();
            Assert.Contains("conn-0", connectionIds);
            Assert.Contains("conn-1", connectionIds);
            Assert.Contains("conn-2", connectionIds);
            AssertDeletedPayload(payload, messageId.Value, channelId);
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task DeleteMessageInPrivateChannelDoesNotNotifyUnauthorizedMember()
    {
        UserId ownerId = new(Guid.NewGuid());
        UserId otherMemberId = new(Guid.NewGuid());
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        Guid channelId = Guid.NewGuid();
        MessageId messageId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty },
            new UserEntity { Id = otherMemberId, Name = "other", Avatar = string.Empty },
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = otherMemberId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = actorId, ServerId = serverId });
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
        Db.Messages.Add(new MessageEntity
        {
            Id = messageId,
            FromUserId = actorId,
            Kind = MessageKindEntity.Text,
            Text = "secret",
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = false,
            ChatRef = new ChatRefEntity { ChatId = channelId, ChatKind = ChatKindEntity.TextChannel }
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSessions.Bind("conn-owner", new ClientId(Guid.NewGuid()), ownerId);
        SocketSessions.Bind("conn-actor", new ClientId(Guid.NewGuid()), actorId);
        SocketSessions.Bind("conn-other", new ClientId(Guid.NewGuid()), otherMemberId);
        Gateway.Calls.Clear();
        using ChatMessageDeletedDispatchWorker worker = CreateDeleteWorker();
        await worker.StartAsync(TestContext.Current.CancellationToken);
        try
        {
            Result result = await Mediator.Send(
                new DeleteMessageCommand(messageId.Value),
                TestContext.Current.CancellationToken);
            Assert.True(result.IsSuccess);
            (IReadOnlyCollection<string> connectionIds, object? payload) =
                await AssertEventuallyDeletedCallAsync();
            Assert.Contains("conn-owner", connectionIds);
            Assert.Contains("conn-actor", connectionIds);
            Assert.DoesNotContain("conn-other", connectionIds);
            AssertDeletedPayload(payload, messageId.Value, channelId);
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task DeleteAlreadyDeletedMessageDoesNotEmitChatMessageDeleted()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        MessageId messageId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = peerId, Name = "peer", Avatar = string.Empty });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId });
        Db.Messages.Add(new MessageEntity
        {
            Id = messageId,
            FromUserId = actorId,
            Kind = MessageKindEntity.Text,
            Text = "gone",
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = true,
            ChatRef = new ChatRefEntity { ChatId = dialogueId, ChatKind = ChatKindEntity.Dialogue }
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Gateway.Calls.Clear();
        using ChatMessageDeletedDispatchWorker worker = CreateDeleteWorker();
        await worker.StartAsync(TestContext.Current.CancellationToken);
        try
        {
            Result result = await Mediator.Send(
                new DeleteMessageCommand(messageId.Value),
                TestContext.Current.CancellationToken);
            Assert.True(result.IsFailure);
            await Task.Delay(200);
            Assert.DoesNotContain(
                Gateway.Calls,
                c => c.Method == "chat.message.deleted");
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }
    }

    private ChatMessageDeletedDispatchWorker CreateDeleteWorker() =>
        new(
            DeletedChannel,
            SocketSessions,
            Gateway,
            NullLogger<ChatMessageDeletedDispatchWorker>.Instance);

    private async Task<(IReadOnlyCollection<string> ConnectionIds, object? Payload)> AssertEventuallyDeletedCallAsync(
        int timeoutMs = 5000)
    {
        int waited = 0;
        while (waited < timeoutMs)
        {
            var call = Gateway.Calls.FirstOrDefault(c => c.Method == "chat.message.deleted");
            if (call != default)
                return (call.ConnectionIds, call.Payload);
            await Task.Delay(50);
            waited += 50;
        }

        string methods = Gateway.Calls.Count == 0
            ? "<none>"
            : string.Join(", ", Gateway.Calls.Select(c => c.Method));
        throw new ArgumentException(
            $"No socket call with method 'chat.message.deleted' within {timeoutMs}ms. Captured methods: {methods}");
    }

    private static void AssertDeletedPayload(object? payload, Guid expectedMessageId, Guid expectedChatId)
    {
        Assert.NotNull(payload);
        MessageDeletedEvent @event = (MessageDeletedEvent)payload;
        Assert.Equal(expectedMessageId, @event.MessageId.Value);
        Assert.Equal(expectedChatId, @event.ChatId.Value);
    }
}