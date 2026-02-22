using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;
using Domain.Utils;

public class InviteLinkTests
{
    [Fact]
    public void CreateInviteLinkFailEmptyId()
    {
        Result<InviteLink> createInviteLinkResult = InviteLink.Create(
            null,
            new ServerId(Guid.NewGuid()),
            null
        );
        Assert.True(createInviteLinkResult.IsFailure);
        Assert.Equal("Идентификатор приглашения не может быть пустым.", createInviteLinkResult.Error);
    }

    [Fact]
    public void CreateInviteLinkFailEmptyServerId()
    {
        Result<InviteLink> createInviteLinkResult = InviteLink.Create(
            new InviteLinkId(Guid.NewGuid()),
            null,
            null
        );
        Assert.True(createInviteLinkResult.IsFailure);
        Assert.Equal("Идентификатор сервера не может быть пустым.", createInviteLinkResult.Error);
    }

    [Fact]
    public void CreateInviteLinkSuccess()
    {
        var inviteLinkId = new InviteLinkId(Guid.NewGuid());
        Result<InviteLink> createInviteLinkResult = InviteLink.Create(
            inviteLinkId,
            new ServerId(Guid.NewGuid()),
            null
        );
        Assert.True(createInviteLinkResult.IsSuccess);
        Assert.Equal(inviteLinkId, createInviteLinkResult.Value.Id);
    }
}