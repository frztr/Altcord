using ApplicationLayer.Auth;
using ApplicationLayer.Chat.Send;
using Domain.Aggregates.User;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Chat;

public sealed class SendMessageCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorSendsMessageToExistingDialogueWhenActorIsRoomMember()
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
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        var result = await Mediator.Send(
            new SendMessageCommand(dialogueId, "hello"),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.MessageIds);
        int persistedCount = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
            .CountAsync(Db.Messages, m =>
                m.ChatRef.ChatId == dialogueId &&
                m.FromUserId == actorId &&
                m.Text == "hello", TestContext.Current.CancellationToken);
        Assert.Equal(1, persistedCount);
    }

    [Fact]
    public async Task MediatorCreatesDialogueWhenTargetIsOtherUserIdAndDialogueMissing()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId otherId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = otherId, Name = "other", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        var result = await Mediator.Send(
            new SendMessageCommand(otherId.Value, "first message"),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.MessageIds);
        List<Guid> actorDialogues = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
            .ToListAsync(Db.Set<DialogueUserEntity>()
                .Where(x => x.UserId == actorId)
                .Select(x => x.DialogueId), TestContext.Current.CancellationToken);
        Guid createdDialogueId = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
            .SingleAsync(Db.Set<DialogueUserEntity>()
                .Where(x => x.UserId == otherId && actorDialogues.Contains(x.DialogueId))
                .Select(x => x.DialogueId), TestContext.Current.CancellationToken);
        int persistedCount = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
            .CountAsync(Db.Messages, m =>
                m.ChatRef.ChatId == createdDialogueId &&
                m.FromUserId == actorId &&
                m.Text == "first message", TestContext.Current.CancellationToken);
        Assert.Equal(1, persistedCount);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenActorIsNotRoomMember()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId member1Id = new(Guid.NewGuid());
        UserId member2Id = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = member1Id, Name = "member1", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = member2Id, Name = "member2", Avatar = string.Empty });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = member1Id, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = member2Id, DialogueId = dialogueId }
        );
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        var result = await Mediator.Send(
            new SendMessageCommand(dialogueId, "hello"),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не состоит в данном чате.", result.Error);
        int persistedCount = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
            .CountAsync(Db.Messages, m => m.ChatRef.ChatId == dialogueId, TestContext.Current.CancellationToken);
        Assert.Equal(0, persistedCount);
    }

    [Fact]
    public async Task MediatorAcceptsImageAndFileAttachmentTypesCaseInsensitive()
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
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<SendMessageResultDto> result = await Mediator.Send(
            new SendMessageCommand(
                dialogueId,
                "",
                [
                    new SendMessageAttachmentDto("IMAGE", "bucket/a.png", 100),
                    new SendMessageAttachmentDto("File", "bucket/b.bin", 200)
                ]),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.MessageIds.Count);
    }

    [Fact]
    public async Task MediatorReturnsFailureForUnknownAttachmentType()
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
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<SendMessageResultDto> result = await Mediator.Send(
            new SendMessageCommand(dialogueId, "", [new SendMessageAttachmentDto("video", "x", 1)]),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Неизвестный тип вложения: video.", result.Error);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenAttachmentPathInvalid()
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
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<SendMessageResultDto> result = await Mediator.Send(
            new SendMessageCommand(dialogueId, "", [new SendMessageAttachmentDto("image", "   ", 10)]),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Путь к файлу не может быть пустым.", result.Error);
    }
}