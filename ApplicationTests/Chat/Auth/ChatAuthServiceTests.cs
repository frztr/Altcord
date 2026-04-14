using ApplicationLayer.Chat.Auth;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Utils;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace ApplicationTests.Chat.Auth;

public sealed class ChatAuthServiceTests(
    ITestOutputHelper output,
    ChatAuthServiceTestsFixture fixture)
    : TestBedWithDI<ChatAuthServiceTestsFixture>(output, fixture)
{
    [Inject] private IChatAuthService ChatAuthService { get; set; } = null!;
    [Inject] private Mock<IUserRepository> UserRepoMock { get; set; } = null!;
    [Inject] private Mock<IChatRepository> ChatRepoMock { get; set; } = null!;
    [Inject] private Mock<IServerRepository> ServerRepoMock { get; set; } = null!;

    [Fact]
    public async Task AuthorizeReturnsSuccessForRoomMember()
    {
        UserId actorId = new(Guid.NewGuid());
        UserId peerId = new(Guid.NewGuid());
        User actor = User.Create(actorId, "actor").Value;
        User peer = User.Create(peerId, "peer").Value;
        Dialogue dialogue = Dialogue.Create(new DialogueId(Guid.NewGuid()), actor.Id, peer.Id, null).Value;
        UserRepoMock.Setup(x => x.GetById(actorId)).Returns(actor);
        ChatRepoMock.Setup(x => x.GetById(It.IsAny<IChatId>())).Returns(dialogue);
        Result result = await ChatAuthService.Authorize(dialogue, actorId, CancellationToken.None);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task AuthorizeReturnsFailureForRoomNonMember()
    {
        UserId actorId = new(Guid.NewGuid());
        UserId m1 = new(Guid.NewGuid());
        UserId m2 = new(Guid.NewGuid());
        User actor = User.Create(actorId, "actor").Value;
        User member1 = User.Create(m1, "m1").Value;
        User member2 = User.Create(m2, "m2").Value;
        Dialogue dialogue = Dialogue.Create(new DialogueId(Guid.NewGuid()), member1.Id, member2.Id, null).Value;
        UserRepoMock.Setup(x => x.GetById(actorId)).Returns(actor);
        ChatRepoMock.Setup(x => x.GetById(It.IsAny<IChatId>())).Returns(dialogue);
        Result result = await ChatAuthService.Authorize(dialogue, actorId, CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не состоит в данном чате.", result.Error);
    }

    [Fact]
    public async Task AuthorizeReturnsFailureForPrivateChannelWhenNotAllowed()
    {
        UserId actorId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        User actor = User.Create(actorId, "actor", servers: [serverId]).Value;
        Server server = Server.Create(serverId, new UserId(Guid.NewGuid()), "Guild").Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "private",
            serverId,
            isPrivate: true,
            allowedUsers: [new UserId(Guid.NewGuid())]
        ).Value;
        UserRepoMock.Setup(x => x.GetById(actorId)).Returns(actor);
        ChatRepoMock.Setup(x => x.GetById(It.IsAny<IChatId>())).Returns(channel);
        ServerRepoMock.Setup(x => x.GetById(serverId)).Returns(server);
        Result result = await ChatAuthService.Authorize(channel, actorId, CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь actor не имеет доступа к данному каналу.", result.Error);
    }

    [Fact]
    public async Task AuthorizeReturnsSuccessForServerOwnerInPrivateChannelEvenIfNotAllowed()
    {
        UserId ownerId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        User owner = User.Create(ownerId, "owner", servers: [serverId]).Value;
        Server server = Server.Create(serverId, ownerId, "Guild").Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "private",
            serverId,
            isPrivate: true,
            allowedUsers: [new UserId(Guid.NewGuid())]
        ).Value;
        UserRepoMock.Setup(x => x.GetById(ownerId)).Returns(owner);
        ServerRepoMock.Setup(x => x.GetById(serverId)).Returns(server);
        Result result = await ChatAuthService.Authorize(channel, ownerId, CancellationToken.None);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task AuthorizeReturnsFailureForServerMemberInPrivateChannelWhenNotAllowed()
    {
        UserId ownerId = new(Guid.NewGuid());
        UserId memberId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        User member = User.Create(memberId, "member", servers: [serverId]).Value;
        Server server = Server.Create(serverId, ownerId, "Guild").Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "private",
            serverId,
            isPrivate: true,
            allowedUsers: [new UserId(Guid.NewGuid())]
        ).Value;
        UserRepoMock.Setup(x => x.GetById(memberId)).Returns(member);
        ServerRepoMock.Setup(x => x.GetById(serverId)).Returns(server);
        Result result = await ChatAuthService.Authorize(channel, memberId, CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь member не имеет доступа к данному каналу.", result.Error);
    }
}