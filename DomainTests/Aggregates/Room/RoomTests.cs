using Domain.Aggregates.Dialogue;
using Domain.Aggregates.User;

namespace DomainTests.Aggregates.Room;

public class RoomTests
{
    [Fact]
    public void HasMemberReturnsTrueForDialogueMember()
    {
        User member = User.Create(new UserId(Guid.NewGuid()), "member").Value;
        User peer = User.Create(new UserId(Guid.NewGuid()), "peer").Value;
        Dialogue dialogue = Dialogue.Create(new DialogueId(Guid.NewGuid()), member.Id, peer.Id, null).Value;
        bool result = dialogue.HasMember(member);
        Assert.True(result);
    }

    [Fact]
    public void HasMemberReturnsFalseForUserOutsideDialogue()
    {
        User member = User.Create(new UserId(Guid.NewGuid()), "member").Value;
        User peer = User.Create(new UserId(Guid.NewGuid()), "peer").Value;
        User outsider = User.Create(new UserId(Guid.NewGuid()), "outsider").Value;
        Dialogue dialogue = Dialogue.Create(new DialogueId(Guid.NewGuid()), member.Id, peer.Id, null).Value;
        bool result = dialogue.HasMember(outsider);
        Assert.False(result);
    }

    [Fact]
    public void HasMemberThrowsWhenUserIsNull()
    {
        User member = User.Create(new UserId(Guid.NewGuid()), "member").Value;
        User peer = User.Create(new UserId(Guid.NewGuid()), "peer").Value;
        Dialogue dialogue = Dialogue.Create(new DialogueId(Guid.NewGuid()), member.Id, peer.Id, null).Value;
        Assert.Throws<ArgumentNullException>(() => dialogue.HasMember(null!));
    }
}