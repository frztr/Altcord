using ApplicationLayer.Auth;
using ApplicationLayer.Chat.SendMessage;
using Domain.Aggregates.User;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Chat;

public sealed class SendMessageCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorSendsMessageToDialogueWhenActorIsRoomMember()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = peerId, Name = "peer", Avatar = string.Empty });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity
                { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity
                { UserId = peerId, DialogueId = dialogueId }
        );
        await Db.SaveChangesAsync();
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
                m.Text == "hello");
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
            new DialogueUserEntity
                { UserId = member1Id, DialogueId = dialogueId },
            new DialogueUserEntity
                { UserId = member2Id, DialogueId = dialogueId }
        );
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        var result = await Mediator.Send(
            new SendMessageCommand(dialogueId, "hello"),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не состоит в данном чате.", result.Error);
        int persistedCount = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
            .CountAsync(Db.Messages, m => m.ChatRef.ChatId == dialogueId);
        Assert.Equal(0, persistedCount);
    }
}