using ApplicationLayer.Auth;
using ApplicationLayer.Chat.Get;
using Domain.Aggregates.Message;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Testing.Fixtures;

namespace ApplicationTests.Chat;

public sealed class GetChatMessagesQueryIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorReturnsOnlyNotDeletedMessagesCapsTo50AndReturnsTotal()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = peerId, Name = "peer", Avatar = string.Empty });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId }
        );
        for (int i = 0; i < 120; i++)
        {
            Db.Messages.Add(new MessageEntity
            {
                Id = new Domain.Aggregates.Message.MessageId(Guid.NewGuid()),
                FromUserId = actorId,
                DateTimeSent = DateTime.UtcNow.AddSeconds(i),
                IsDeleted = false,
                Kind = MessageKindEntity.Text,
                Text = $"msg-{i}",
                ChatRef = new ChatRefEntity
                {
                    ChatId = dialogueId,
                    ChatKind = ChatKindEntity.Dialogue
                }
            });
        }
        for (int i = 0; i < 10; i++)
        {
            Db.Messages.Add(new MessageEntity
            {
                Id = new Domain.Aggregates.Message.MessageId(Guid.NewGuid()),
                FromUserId = actorId,
                DateTimeSent = DateTime.UtcNow.AddMinutes(10).AddSeconds(i),
                IsDeleted = true,
                Kind = MessageKindEntity.Text,
                Text = $"deleted-{i}",
                ChatRef = new ChatRefEntity
                {
                    ChatId = dialogueId,
                    ChatKind = ChatKindEntity.Dialogue
                }
            });
        }
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        var result = await Mediator.Send(
            new GetChatMessagesQuery(dialogueId, 500, 0),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal(50, result.Value.Messages.Count);
        Assert.Equal(120, result.Value.Total);
        Assert.Equal("msg-119", result.Value.Messages.First().Text);
        Assert.Equal("msg-70", result.Value.Messages.Last().Text);
        Assert.DoesNotContain(result.Value.Messages, m => (m.Text ?? string.Empty).StartsWith("deleted-"));
    }
    
    [Fact]
    public async Task MediatorAppliesSkipForNotDeletedMessages()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = peerId, Name = "peer", Avatar = string.Empty });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId }
        );
        for (int i = 0; i < 80; i++)
        {
            Db.Messages.Add(new MessageEntity
            {
                Id = new Domain.Aggregates.Message.MessageId(Guid.NewGuid()),
                FromUserId = actorId,
                DateTimeSent = DateTime.UtcNow.AddSeconds(i),
                IsDeleted = false,
                Kind = MessageKindEntity.Text,
                Text = $"msg-{i}",
                ChatRef = new ChatRefEntity
                {
                    ChatId = dialogueId,
                    ChatKind = ChatKindEntity.Dialogue
                }
            });
        }
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        var result = await Mediator.Send(
            new GetChatMessagesQuery(dialogueId, 50, 10),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal(50, result.Value.Messages.Count);
        Assert.Equal(80, result.Value.Total);
        Assert.Equal("msg-69", result.Value.Messages.First().Text);
        Assert.Equal("msg-20", result.Value.Messages.Last().Text);
    }
    
    [Fact]
    public async Task MediatorResolvesDialogueByOtherUserIdWhenExists()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = peerId, Name = "peer", Avatar = string.Empty });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId }
        );
        Db.Messages.Add(new MessageEntity
        {
            Id = new Domain.Aggregates.Message.MessageId(Guid.NewGuid()),
            FromUserId = peerId,
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = false,
            Kind = MessageKindEntity.Text,
            Text = "hello-from-peer",
            ChatRef = new ChatRefEntity
            {
                ChatId = dialogueId,
                ChatKind = ChatKindEntity.Dialogue
            }
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        var result = await Mediator.Send(
            new GetChatMessagesQuery(peerId.Value, 50, 0),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.Messages);
        Assert.Equal(1, result.Value.Total);
        Assert.Equal("hello-from-peer", result.Value.Messages[0].Text);
    }
    
    [Fact]
    public async Task MediatorReturnsFailureWhenActorHasNoAccessToPrivateTextChannel()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        UserId allowedUserId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid textChannelId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = allowedUserId, Name = "allowed", Avatar = string.Empty });
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = actorId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = allowedUserId, ServerId = serverId }
        );
        var server = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        };
        var text = new TextChannelEntity
        {
            Id = textChannelId,
            ServerId = serverId,
            Name = "private-chat",
            IsPrivate = true,
            Server = server
        };
        text.AllowedUsers.Add(new TextChannelAllowedUserEntity
        {
            TextChannelId = textChannelId,
            UserId = allowedUserId
        });
        server.TextChannels.Add(text);
        Db.Servers.Add(server);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        var result = await Mediator.Send(
            new GetChatMessagesQuery(textChannelId, 50, 0),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь actor не имеет доступа к данному каналу.", result.Error);
    }
    
    [Fact]
    public async Task MediatorReturnsFailureWhenChatIdEqualsActorUserId()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity
        {
            Id = actorId,
            Name = "actor",
            Avatar = string.Empty
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        var result = await Mediator.Send(
            new GetChatMessagesQuery(actorId.Value, 50, 0),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Нельзя создать диалог с самим собой.", result.Error);
    }
    
    [Fact]
    public async Task MediatorReturnsSignedUrlsForImageAndFileMessageAttachments()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = peerId, Name = "peer", Avatar = string.Empty });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId });
        MessageId imageMsgId = new(Guid.NewGuid());
        MessageId fileMsgId = new(Guid.NewGuid());
        Db.Messages.Add(new MessageEntity
        {
            Id = imageMsgId,
            FromUserId = actorId,
            DateTimeSent = DateTime.UtcNow,
            IsDeleted = false,
            Kind = MessageKindEntity.Image,
            Text = null,
            ChatRef = new ChatRefEntity { ChatId = dialogueId, ChatKind = ChatKindEntity.Dialogue },
            Attachments =
            [
                new MessageAttachmentEntity
                {
                    Id = Guid.NewGuid(),
                    MessageId = imageMsgId,
                    Type = MessageAttachmentType.IMAGE,
                    Src = "store/img.png",
                    Size = 100
                }
            ]
        });
        Db.Messages.Add(new MessageEntity
        {
            Id = fileMsgId,
            FromUserId = actorId,
            DateTimeSent = DateTime.UtcNow.AddSeconds(1),
            IsDeleted = false,
            Kind = MessageKindEntity.File,
            Text = null,
            ChatRef = new ChatRefEntity { ChatId = dialogueId, ChatKind = ChatKindEntity.Dialogue },
            Attachments =
            [
                new MessageAttachmentEntity
                {
                    Id = Guid.NewGuid(),
                    MessageId = fileMsgId,
                    Type = MessageAttachmentType.FILE,
                    Src = "store/doc.pdf",
                    Size = 200
                }
            ]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<GetChatMessagesResultDto> result = await Mediator.Send(
            new GetChatMessagesQuery(dialogueId, 10, 0),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Messages.Count);
        ChatMessageDto imageDto = result.Value.Messages.Single(m => m.Kind == "image");
        Assert.Single(imageDto.Attachments);
        Assert.Equal("image", imageDto.Attachments[0].Type);
        Assert.Equal("signed://store/img.png", imageDto.Attachments[0].Src);
        Assert.Equal(100, imageDto.Attachments[0].Size);
        ChatMessageDto fileDto = result.Value.Messages.Single(m => m.Kind == "file");
        Assert.Single(fileDto.Attachments);
        Assert.Equal("file", fileDto.Attachments[0].Type);
        Assert.Equal("signed://store/doc.pdf", fileDto.Attachments[0].Src);
        Assert.Equal(200, fileDto.Attachments[0].Size);
    }
}