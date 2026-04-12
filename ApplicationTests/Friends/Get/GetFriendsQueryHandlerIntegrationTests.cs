using ApplicationLayer.Auth;
using ApplicationLayer.Common;
using ApplicationLayer.DTO;
using ApplicationLayer.Friends.Get;
using ApplicationLayer.Users.GetInfo;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Friends.Get;

public sealed class GetFriendsQueryHandlerIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private IUserFriendReadService UserFriendReadService => GetService<IUserFriendReadService>();
    
    [Fact]
    public async Task HandleReturnsFriendsWithTotalAndPaging()
    {
        UserId userId = new(Guid.NewGuid());
        UserId friend1Id = new(Guid.NewGuid());
        UserId friend2Id = new(Guid.NewGuid());
        UserId friend3Id = new(Guid.NewGuid());
        DbContext.Users.AddRange(
            new UserEntity { Id = userId, Name = "alice", Avatar = string.Empty },
            new UserEntity { Id = friend1Id, Name = "bob", Avatar = string.Empty },
            new UserEntity { Id = friend2Id, Name = "charlie", Avatar = string.Empty },
            new UserEntity { Id = friend3Id, Name = "dave", Avatar = string.Empty }
        );
        DbContext.Set<UserFriendEntity>().AddRange(
            new UserFriendEntity { UserId = userId, FriendUserId = friend1Id },
            new UserFriendEntity { UserId = userId, FriendUserId = friend2Id },
            new UserFriendEntity { UserId = userId, FriendUserId = friend3Id }
        );
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        GetFriendsQueryHandler handler = CreateAuthenticatedHandler(userId);
        Result<ResultSet<SimpleUserDto>> result =
            await handler.Handle(new GetFriendsQuery(1, 1), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Value.Total);
        Assert.Single(result.Value.Items);
    }
    
    [Fact]
    public async Task HandleReturnsFailureWhenTakeInvalid()
    {
        UserId userId = new(Guid.NewGuid());
        DbContext.Users.Add(new UserEntity { Id = userId, Name = "alice", Avatar = string.Empty });
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        GetFriendsQueryHandler handler = CreateAuthenticatedHandler(userId);
        Result<ResultSet<SimpleUserDto>> result =
            await handler.Handle(new GetFriendsQuery(0, 101), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Take must be in range 1..100.", result.Error);
    }
    
    [Fact]
    public async Task HandleThrowsEntityNotFoundWhenCurrentUserDoesNotExist()
    {
        UserId userId = new(Guid.NewGuid());
        GetFriendsQueryHandler handler = CreateAuthenticatedHandler(userId);
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            handler.Handle(new GetFriendsQuery(0, 10), CancellationToken.None));
    }
    
    [Fact]
    public async Task HandleThrowsUnauthorizedWhenCurrentUserUnauthenticated()
    {
        GetFriendsQueryHandler handler = CreateUnauthenticatedHandler();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(new GetFriendsQuery(0, 10), CancellationToken.None));
    }
    
    private GetFriendsQueryHandler CreateAuthenticatedHandler(UserId userId)
    {
        ICurrentUser currentUser = new TestCurrentUser(isAuthenticated: true, userId: userId);
        return new GetFriendsQueryHandler(currentUser, UserFriendReadService);
    }
    
    private GetFriendsQueryHandler CreateUnauthenticatedHandler()
    {
        ICurrentUser currentUser = new TestCurrentUser(isAuthenticated: false, userId: null);
        return new GetFriendsQueryHandler(currentUser, UserFriendReadService);
    }
    
    private sealed class TestCurrentUser(bool isAuthenticated, UserId? userId) : ICurrentUser
    {
        public bool IsAuthenticated { get; } = isAuthenticated;
        public UserId? UserId { get; } = userId;
        public UserId GetRequiredUserId() =>
            UserId ?? throw new UnauthorizedAccessException("Authenticated user id is required.");
    }
    
    [Fact]
    public async Task HandleReturnsFriendsInStableOrderByNameThenId()
    {
        UserId userId = new(Guid.NewGuid());
        UserId sameNameA = new(Guid.Parse("00000000-0000-0000-0000-000000000001"));
        UserId sameNameB = new(Guid.Parse("00000000-0000-0000-0000-000000000002"));
        UserId bobId = new(Guid.NewGuid());
        DbContext.Users.AddRange(
            new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty },
            new UserEntity { Id = sameNameB, Name = "anna", Avatar = string.Empty },
            new UserEntity { Id = bobId, Name = "bob", Avatar = string.Empty },
            new UserEntity { Id = sameNameA, Name = "anna", Avatar = string.Empty }
        );
        DbContext.Set<UserFriendEntity>().AddRange(
            new UserFriendEntity { UserId = userId, FriendUserId = sameNameB },
            new UserFriendEntity { UserId = userId, FriendUserId = bobId },
            new UserFriendEntity { UserId = userId, FriendUserId = sameNameA }
        );
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        GetFriendsQueryHandler handler = CreateAuthenticatedHandler(userId);
        Result<ResultSet<SimpleUserDto>> result =
            await handler.Handle(new GetFriendsQuery(0, 10), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Value.Total);
        List<SimpleUserDto> items = result.Value.Items;
        Assert.Equal(3, items.Count);
        Assert.Equal("anna", items[0].Name);
        Assert.Equal(sameNameA.Value, items[0].Id);
        Assert.Equal("anna", items[1].Name);
        Assert.Equal(sameNameB.Value, items[1].Id);
        Assert.Equal("bob", items[2].Name);
        Assert.Equal(bobId.Value, items[2].Id);
    }
}