using ApplicationLayer.Auth;
using ApplicationLayer.Chat.Delete;
using Domain.Aggregates.Message;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Testing.Fixtures;

namespace ApplicationTests.Chat;

public sealed class DeleteMessageCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task SenderCanDeleteOwnMessageInDialogue()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        MessageId messageId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = peerId, Name = "peer", Avatar = string.Empty }
        );
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId }
        );
        Db.Messages.Add(new MessageEntity
        {
            Id = messageId,
            FromUserId = actorId,
            Kind = MessageKindEntity.Text,
            Text = "hello",
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = false,
            ChatRef = new ChatRefEntity { ChatId = dialogueId, ChatKind = ChatKindEntity.Dialogue }
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteMessageCommand(messageId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        bool deleted = await Db.Messages
            .Where(x => x.Id == messageId)
            .Select(x => x.IsDeleted)
            .SingleAsync();
        Assert.True(deleted);
    }
    
    [Fact]
    public async Task NonSenderCannotDeleteInDialogue()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId senderId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        MessageId messageId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = senderId, Name = "sender", Avatar = string.Empty }
        );
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = senderId, DialogueId = dialogueId }
        );
        Db.Messages.Add(new MessageEntity
        {
            Id = messageId,
            FromUserId = senderId,
            Kind = MessageKindEntity.Text,
            Text = "hello",
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = false,
            ChatRef = new ChatRefEntity { ChatId = dialogueId, ChatKind = ChatKindEntity.Dialogue }
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteMessageCommand(messageId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Удалить чужое сообщение в этом чате нельзя.", result.Error);
    }
    
    [Fact]
    public async Task ServerOwnerCanDeleteOthersMessageInPrivateChannel()
    {
        UserId ownerId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId senderId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid channelId = Guid.NewGuid();
        MessageId messageId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty },
            new UserEntity { Id = senderId, Name = "sender", Avatar = string.Empty }
        );
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = senderId, ServerId = serverId }
        );
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild",
            TextChannels =
            [
                new TextChannelEntity
                {
                    Id = channelId,
                    ServerId = serverId,
                    Name = "private",
                    IsPrivate = true
                }
            ]
        });
        Db.Messages.Add(new MessageEntity
        {
            Id = messageId,
            FromUserId = senderId,
            Kind = MessageKindEntity.Text,
            Text = "mod me",
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = false,
            ChatRef = new ChatRefEntity { ChatId = channelId, ChatKind = ChatKindEntity.TextChannel }
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteMessageCommand(messageId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        bool deleted = await Db.Messages
            .Where(x => x.Id == messageId)
            .Select(x => x.IsDeleted)
            .SingleAsync();
        Assert.True(deleted);
    }
    
    [Fact]
    public async Task NonOwnerCannotDeleteOthersMessageInChannel()
    {
        UserId ownerId = new(Guid.NewGuid());
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId senderId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid channelId = Guid.NewGuid();
        MessageId messageId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty },
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = senderId, Name = "sender", Avatar = string.Empty }
        );
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = actorId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = senderId, ServerId = serverId }
        );
        TextChannelEntity channel = new()
        {
            Id = channelId,
            ServerId = serverId,
            Name = "private",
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
            FromUserId = senderId,
            Kind = MessageKindEntity.Text,
            Text = "can't delete",
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = false,
            ChatRef = new ChatRefEntity { ChatId = channelId, ChatKind = ChatKindEntity.TextChannel }
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteMessageCommand(messageId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Недостаточно прав для удаления чужого сообщения.", result.Error);
    }
    
    [Fact]
    public async Task DeletingAlreadyDeletedMessageReturnsFailure()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        MessageId messageId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = peerId, Name = "peer", Avatar = string.Empty }
        );
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId }
        );
        Db.Messages.Add(new MessageEntity
        {
            Id = messageId,
            FromUserId = actorId,
            Kind = MessageKindEntity.Text,
            Text = "already deleted",
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = true,
            ChatRef = new ChatRefEntity { ChatId = dialogueId, ChatKind = ChatKindEntity.Dialogue }
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteMessageCommand(messageId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Сообщение уже удалено.", result.Error);
    }
}