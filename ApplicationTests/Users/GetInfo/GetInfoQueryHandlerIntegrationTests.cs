using ApplicationLayer.Auth;
using ApplicationLayer.DTO;
using ApplicationLayer.Users.GetInfo;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Users.GetInfo;

public sealed class GetInfoQueryHandlerIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private IUserRepository UserRepository => GetService<IUserRepository>();

    private IUserServersReadService UserServersReadService => GetService<IUserServersReadService>();

    private IUserChatReadService UserChatReadService => GetService<IUserChatReadService>();

    private IUserFriendReadService UserFriendReadService => GetService<IUserFriendReadService>();

    [Fact]
    public async Task HandleReturnsUserInfoWithEmptyCollectionsWhenNoRelationsExist()
    {
        UserId userId = new UserId(Guid.NewGuid());
        DbContext.Users.Add(new UserEntity
        {
            Id = userId,
            Name = "alice",
            Avatar = string.Empty
        });
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        GetInfoQueryHandler handler = CreateAuthenticatedHandler(userId);
        Result<UserInfoDto> result = await handler.Handle(new GetInfoQuery(), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(userId.Value, result.Value.Id);
        Assert.Equal("alice", result.Value.Name);
        Assert.Empty(result.Value.Friends);
        Assert.Empty(result.Value.Chats);
        Assert.Empty(result.Value.Servers);
    }

    [Fact]
    public async Task HandleReturnsFriendsChatsAndServersWhenRelationsExist()
    {
        UserId userId = new UserId(Guid.NewGuid());
        UserId friendUserId = new UserId(Guid.NewGuid());
        ServerId serverId = new ServerId(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Guid groupId = Guid.NewGuid();
        DbContext.Users.Add(new UserEntity
        {
            Id = userId,
            Name = "alice",
            Avatar = string.Empty
        });
        DbContext.Users.Add(new UserEntity
        {
            Id = friendUserId,
            Name = "bob",
            Avatar = string.Empty
        });
        DbContext.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = userId,
            Name = "my-server"
        });
        DbContext.Set<UserFriendEntity>().Add(new UserFriendEntity
        {
            UserId = userId,
            FriendUserId = friendUserId
        });
        DbContext.Set<UserServerMembershipEntity>().Add(new UserServerMembershipEntity
        {
            UserId = userId,
            ServerId = serverId
        });
        DbContext.Dialogues.Add(new DialogueEntity
        {
            Id = dialogueId,
            ActiveCallId = null
        });
        DbContext.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null
        });
        DbContext.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity
                { UserId = userId, DialogueId = dialogueId },
            new DialogueUserEntity
                { UserId = friendUserId, DialogueId = dialogueId });
        DbContext.Set<GroupUserEntity>().AddRange(
            new GroupUserEntity
                { UserId = userId, GroupId = groupId });
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        GetInfoQueryHandler handler = CreateAuthenticatedHandler(userId);
        Result<UserInfoDto> result = await handler.Handle(new GetInfoQuery(), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(userId.Value, result.Value.Id);
        Assert.Equal("alice", result.Value.Name);
        SimpleUserDto friend = Assert.Single(result.Value.Friends);
        Assert.Equal(friendUserId.Value, friend.Id);
        Assert.Equal("bob", friend.Name);
        UserServerDto server = Assert.Single(result.Value.Servers);
        Assert.Equal(serverId.Value, server.Id);
        Assert.Equal("my-server", server.Name);
        Assert.Equal(2, result.Value.Chats.Count);
        SimpleChatDto dialogueChat = Assert.Single(result.Value.Chats.Where(chat => chat.ChatId == dialogueId));
        Assert.Equal("dialogue", dialogueChat.ChatType);
        Assert.Equal(2, dialogueChat.Users.Count);
        Assert.Contains(dialogueChat.Users, user => user.Id == userId.Value && user.Name == "alice");
        Assert.Contains(dialogueChat.Users, user => user.Id == friendUserId.Value && user.Name == "bob");
        SimpleChatDto groupChat = Assert.Single(result.Value.Chats.Where(chat => chat.ChatId == groupId));
        Assert.Equal("group", groupChat.ChatType);
        Assert.Single(groupChat.Users);
        Assert.Equal(userId.Value, groupChat.Users[0].Id);
        Assert.Equal("alice", groupChat.Users[0].Name);
    }

    [Fact]
    public async Task HandleThrowsEntityNotFoundExceptionWhenUserDoesNotExist()
    {
        UserId userId = new UserId(Guid.NewGuid());
        GetInfoQueryHandler handler = CreateAuthenticatedHandler(userId);
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            handler.Handle(new GetInfoQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task HandleThrowsUnauthorizedAccessExceptionWhenCurrentUserIsUnauthenticated()
    {
        GetInfoQueryHandler handler = CreateUnauthenticatedHandler();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(new GetInfoQuery(), CancellationToken.None));
    }

    private GetInfoQueryHandler CreateAuthenticatedHandler(UserId userId)
    {
        ICurrentUser currentUser = new TestCurrentUser(isAuthenticated: true, userId: userId);
        return new GetInfoQueryHandler(
            currentUser,
            UserRepository,
            UserServersReadService,
            UserFriendReadService,
            UserChatReadService);
    }

    private GetInfoQueryHandler CreateUnauthenticatedHandler()
    {
        ICurrentUser currentUser = new TestCurrentUser(isAuthenticated: false, userId: null);
        return new GetInfoQueryHandler(
            currentUser,
            UserRepository,
            UserServersReadService,
            UserFriendReadService,
            UserChatReadService);
    }

    private sealed class TestCurrentUser(bool isAuthenticated, UserId? userId) : ICurrentUser
    {
        public bool IsAuthenticated { get; } = isAuthenticated;
        public UserId? UserId { get; } = userId;

        public UserId GetRequiredUserId()
        {
            return UserId ?? throw new UnauthorizedAccessException("Authenticated user id is required.");
        }
    }
}