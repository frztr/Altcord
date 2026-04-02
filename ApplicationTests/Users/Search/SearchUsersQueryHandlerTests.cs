using ApplicationLayer.Common;
using ApplicationLayer.Users.GetInfo;
using ApplicationLayer.Users.Search;
using Domain.Utils;

namespace ApplicationTests.Users.Search;

public sealed class SearchUsersQueryHandlerTests
{
    [Fact]
    public async Task HandleReturnsFailureWhenUsernameIsNull()
    {
        FakeUserSearchReadService readService = new();
        SearchUsersQueryHandler handler = new(readService);
        Result<ResultSet<SimpleUserDto>> result =
            await handler.Handle(new SearchUsersQuery(null!, 0, 10), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Username is required.", result.Error);
        Assert.False(readService.WasCalled);
    }
    [Fact]
    public async Task HandleReturnsFailureWhenUsernameIsWhitespace()
    {
        FakeUserSearchReadService readService = new();
        SearchUsersQueryHandler handler = new(readService);
        Result<ResultSet<SimpleUserDto>> result =
            await handler.Handle(new SearchUsersQuery("   ", 0, 10), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Username is required.", result.Error);
        Assert.False(readService.WasCalled);
    }
    [Fact]
    public async Task HandleReturnsFailureWhenSkipIsNegative()
    {
        FakeUserSearchReadService readService = new();
        SearchUsersQueryHandler handler = new(readService);
        Result<ResultSet<SimpleUserDto>> result =
            await handler.Handle(new SearchUsersQuery("alice", -1, 10), CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Skip must be greater than or equal to 0.", result.Error);
        Assert.False(readService.WasCalled);
    }
    [Fact]
    public async Task HandleReturnsFailureWhenTakeIsOutOfRange()
    {
        FakeUserSearchReadService readService = new();
        SearchUsersQueryHandler handler = new(readService);
        Result<ResultSet<SimpleUserDto>> resultTooSmall =
            await handler.Handle(new SearchUsersQuery("alice", 0, 0), CancellationToken.None);
        Result<ResultSet<SimpleUserDto>> resultTooBig =
            await handler.Handle(new SearchUsersQuery("alice", 0, 101), CancellationToken.None);
        Assert.True(resultTooSmall.IsFailure);
        Assert.Equal("Take must be in range 1..100.", resultTooSmall.Error);
        Assert.True(resultTooBig.IsFailure);
        Assert.Equal("Take must be in range 1..100.", resultTooBig.Error);
        Assert.False(readService.WasCalled);
    }
    [Fact]
    public async Task HandleTrimsUsernameAndReturnsSuccess()
    {
        ResultSet<SimpleUserDto> expected =
            new([new SimpleUserDto(Guid.NewGuid(), "alice")], 1);
        FakeUserSearchReadService readService = new(expected);
        SearchUsersQueryHandler handler = new(readService);
        Result<ResultSet<SimpleUserDto>> result =
            await handler.Handle(new SearchUsersQuery("  alice  ", 5, 20), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value.Total);
        Assert.Single(result.Value.Items);
        Assert.True(readService.WasCalled);
        Assert.Equal("alice", readService.LastUsername);
        Assert.Equal(5, readService.LastSkip);
        Assert.Equal(20, readService.LastTake);
    }
    private sealed class FakeUserSearchReadService(ResultSet<SimpleUserDto>? result = null) : IUserSearchReadService
    {
        private readonly ResultSet<SimpleUserDto> _result = result ?? new ResultSet<SimpleUserDto>([], 0);
        public bool WasCalled { get; private set; }
        public string? LastUsername { get; private set; }
        public int LastSkip { get; private set; }
        public int LastTake { get; private set; }
        public Task<ResultSet<SimpleUserDto>> FindByUsername(string username, int skip, int take)
        {
            WasCalled = true;
            LastUsername = username;
            LastSkip = skip;
            LastTake = take;
            return Task.FromResult(_result);
        }
    }
}