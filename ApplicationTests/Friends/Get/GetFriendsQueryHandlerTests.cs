using ApplicationLayer.Auth;
using ApplicationLayer.Common;
using ApplicationLayer.DTO;
using ApplicationLayer.Friends.Get;
using ApplicationLayer.Users.GetInfo;
using Domain.Aggregates.User;
using Domain.Utils;

namespace ApplicationTests.Friends.Get;

public sealed class GetFriendsQueryHandlerTests
{
    [Fact]
    public async Task HandleReturnsFailureWhenSkipIsNegative()
    {
        FakeCurrentUser currentUser = new(isAuthenticated: true, userId: new UserId(Guid.NewGuid()));
        FakeUserFriendReadService readService = new();
        GetFriendsQueryHandler handler = new(currentUser, readService);
        Result<ResultSet<SimpleUserDto>> result =
            await handler.Handle(new GetFriendsQuery(-1, 10), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Skip must be greater than or equal to 0.", result.Error);
        Assert.False(readService.WasCalled);
    }
    [Fact]
    public async Task HandleReturnsFailureWhenTakeIsOutOfRange()
    {
        FakeCurrentUser currentUser = new(isAuthenticated: true, userId: new UserId(Guid.NewGuid()));
        FakeUserFriendReadService readService = new();
        GetFriendsQueryHandler handler = new(currentUser, readService);
        Result<ResultSet<SimpleUserDto>> zeroTake =
            await handler.Handle(new GetFriendsQuery(0, 0), CancellationToken.None);
        Result<ResultSet<SimpleUserDto>> tooBigTake =
            await handler.Handle(new GetFriendsQuery(0, 101), CancellationToken.None);
        Assert.True(zeroTake.IsFailure);
        Assert.Equal("Take must be in range 1..100.", zeroTake.Error);
        Assert.True(tooBigTake.IsFailure);
        Assert.Equal("Take must be in range 1..100.", tooBigTake.Error);
        Assert.False(readService.WasCalled);
    }
    [Fact]
    public async Task HandleReturnsSuccessAndPassesParametersToReadService()
    {
        UserId userId = new(Guid.NewGuid());
        FakeCurrentUser currentUser = new(isAuthenticated: true, userId: userId);
        ResultSet<SimpleUserDto> expected = new(
            [new SimpleUserDto(Guid.NewGuid(), "bob")],
            1);
        FakeUserFriendReadService readService = new(expected);
        GetFriendsQueryHandler handler = new(currentUser, readService);
        Result<ResultSet<SimpleUserDto>> result =
            await handler.Handle(new GetFriendsQuery(5, 20), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value.Total);
        Assert.Single(result.Value.Items);
        Assert.True(readService.WasCalled);
        Assert.Equal(userId, readService.LastUserId);
        Assert.Equal(5, readService.LastSkip);
        Assert.Equal(20, readService.LastTake);
    }
    [Fact]
    public async Task HandleThrowsWhenCurrentUserIsUnauthenticated()
    {
        FakeCurrentUser currentUser = new(isAuthenticated: false, userId: null);
        FakeUserFriendReadService readService = new();
        GetFriendsQueryHandler handler = new(currentUser, readService);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(new GetFriendsQuery(0, 10), CancellationToken.None));
    }
    private sealed class FakeUserFriendReadService(ResultSet<SimpleUserDto>? result = null) : IUserFriendReadService
    {
        private readonly ResultSet<SimpleUserDto> _result = result ?? new ResultSet<SimpleUserDto>([], 0);
        public bool WasCalled { get; private set; }
        public UserId? LastUserId { get; private set; }
        public int LastSkip { get; private set; }
        public int? LastTake { get; private set; }
        public Task<ResultSet<SimpleUserDto>> GetUserFriends(UserId userId, int skip = 0, int? take = null)
        {
            WasCalled = true;
            LastUserId = userId;
            LastSkip = skip;
            LastTake = take;
            return Task.FromResult(_result);
        }
    }
    private sealed class FakeCurrentUser(bool isAuthenticated, UserId? userId) : ICurrentUser
    {
        public bool IsAuthenticated { get; } = isAuthenticated;
        public UserId? UserId { get; } = userId;
        public UserId GetRequiredUserId() =>
            UserId ?? throw new UnauthorizedAccessException("Authenticated user id is required.");
    }
}