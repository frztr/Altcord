using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.User;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace InfrastructureTests.Tests.Mapping;

public sealed class DialogueMapperTests
{
    private readonly DialogueMapper _mapper = new();

    [Fact]
    public void ToEntityMapsUsersAndActiveCall()
    {
        User userOne = User.Create(new UserId(Guid.NewGuid()), "u1").Value;
        User userTwo = User.Create(new UserId(Guid.NewGuid()), "u2").Value;
        Dialogue dialogue = Dialogue.Create(new DialogueId(Guid.NewGuid()), userOne.Id, userTwo.Id, null).Value;
        DialogueEntity entity = _mapper.ToEntity(dialogue);
        Assert.Equal(dialogue.Id.Value, entity.Id);
        Assert.Equal(dialogue.ActiveCallId, entity.ActiveCallId);
        Assert.Equal(2, entity.Users.Count);
        Assert.All(entity.Users, x => Assert.Equal(dialogue.Id.Value, x.DialogueId));
    }

    [Fact]
    public void ToDomainThrowsWhenUsersCountIsNotTwo()
    {
        DialogueEntity entity = new DialogueEntity
        {
            Id = Guid.NewGuid(),
            Users = new List<DialogueUserEntity>
            {
                new()
                {
                    DialogueId = Guid.NewGuid(),
                    UserId = new UserId(Guid.NewGuid())
                }
            }
        };
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => _mapper.ToDomain(entity));
        Assert.Contains("exactly 2 users", exception.Message);
    }

    [Fact]
    public void ApplyToTrackedUpdatesActiveCallAndUsers()
    {
        UserId oldUser = new UserId(Guid.NewGuid());
        UserId newUserOne = new UserId(Guid.NewGuid());
        UserId newUserTwo = new UserId(Guid.NewGuid());
        DialogueId dialogueId = new DialogueId(Guid.NewGuid());
        User domainUserOne = User.Create(newUserOne, "u1").Value;
        User domainUserTwo = User.Create(newUserTwo, "u2").Value;
        Dialogue domain = Dialogue.Create(dialogueId, domainUserOne.Id, domainUserTwo.Id, new CallId(Guid.NewGuid()))
            .Value;
        DialogueEntity tracked = new DialogueEntity
        {
            Id = dialogueId.Value,
            ActiveCallId = null,
            Users = new List<DialogueUserEntity>
            {
                new() { DialogueId = dialogueId.Value, UserId = oldUser },
                new() { DialogueId = dialogueId.Value, UserId = newUserOne }
            }
        };
        _mapper.ApplyToTracked(domain, tracked);
        Assert.Equal(domain.ActiveCallId, tracked.ActiveCallId);
        Assert.Equal(2, tracked.Users.Count);
        Assert.Contains(tracked.Users, x => x.UserId.Equals(newUserOne));
        Assert.Contains(tracked.Users, x => x.UserId.Equals(newUserTwo));
        Assert.DoesNotContain(tracked.Users, x => x.UserId.Equals(oldUser));
    }
}