using ApplicationLayer.Auth;
using ApplicationLayer.Common;
using Domain.Aggregates.User;
using Domain.Utils;
using MediatR;

namespace ApplicationTests.Common;

public sealed class AuthenticatedCommandBehaviorTests
{
    [Fact]
    public async Task ReturnsFailureResultWhenUnauthenticatedAndRequestIsAuthenticatedCommandWithResultResponse()
    {
        FakeCurrentUser currentUser = new FakeCurrentUser(isAuthenticated: false);
        AuthenticatedCommandBehavior<ProtectedResultRequest, Result> behavior =
            new AuthenticatedCommandBehavior<ProtectedResultRequest, Result>(currentUser);
        bool nextCalled = false;

        Task<Result> Next(CancellationToken _)
        {
            nextCalled = true;
            return Task.FromResult(Result.Success());
        }

        Result response = await behavior.Handle(
            new ProtectedResultRequest(),
            Next,
            CancellationToken.None);
        Assert.True(response.IsFailure);
        Assert.Equal("Unauthorized", response.Error);
        Assert.False(nextCalled);
    }
    
    [Fact]
    public async Task ReturnsFailureGenericResultWhenUnauthenticatedAndRequestIsAuthenticatedCommandWithGenericResultResponse()
    {
        FakeCurrentUser currentUser = new FakeCurrentUser(isAuthenticated: false);
        AuthenticatedCommandBehavior<ProtectedGenericResultRequest, Result<int>> behavior =
            new AuthenticatedCommandBehavior<ProtectedGenericResultRequest, Result<int>>(currentUser);
        bool nextCalled = false;

        Task<Result<int>> Next(CancellationToken _)
        {
            nextCalled = true;
            return Task.FromResult(Result<int>.Success(42));
        }

        Result<int> response = await behavior.Handle(
            new ProtectedGenericResultRequest(),
            Next,
            CancellationToken.None);
        Assert.True(response.IsFailure);
        Assert.Equal("Unauthorized", response.Error);
        Assert.False(nextCalled);
    }
    
    [Fact]
    public async Task ThrowsUnauthorizedAccessExceptionWhenUnauthenticatedAndRequestIsAuthenticatedCommandWithNonResultResponse()
    {
        FakeCurrentUser currentUser = new FakeCurrentUser(isAuthenticated: false);
        AuthenticatedCommandBehavior<ProtectedStringRequest, string> behavior =
            new AuthenticatedCommandBehavior<ProtectedStringRequest, string>(currentUser);
        RequestHandlerDelegate<string> next = _ => Task.FromResult("ok");
        UnauthorizedAccessException exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            behavior.Handle(new ProtectedStringRequest(), next, CancellationToken.None));
        Assert.Equal("Unauthorized", exception.Message);
    }
    
    [Fact]
    public async Task CallsNextWhenAuthenticatedAndRequestIsAuthenticatedCommand()
    {
        FakeCurrentUser currentUser = new FakeCurrentUser(isAuthenticated: true);
        AuthenticatedCommandBehavior<ProtectedGenericResultRequest, Result<int>> behavior =
            new AuthenticatedCommandBehavior<ProtectedGenericResultRequest, Result<int>>(currentUser);
        bool nextCalled = false;

        Task<Result<int>> Next(CancellationToken _)
        {
            nextCalled = true;
            return Task.FromResult(Result<int>.Success(7));
        }

        Result<int> response = await behavior.Handle(
            new ProtectedGenericResultRequest(),
            Next,
            CancellationToken.None);
        Assert.True(response.IsSuccess);
        Assert.Equal(7, response.Value);
        Assert.True(nextCalled);
    }
    
    [Fact]
    public async Task CallsNextWhenRequestIsNotAuthenticatedCommandEvenIfUserIsUnauthenticated()
    {
        FakeCurrentUser currentUser = new FakeCurrentUser(isAuthenticated: false);
        AuthenticatedCommandBehavior<PublicResultCommand, Result> behavior =
            new AuthenticatedCommandBehavior<PublicResultCommand, Result>(currentUser);
        bool nextCalled = false;

        Task<Result> Next(CancellationToken _)
        {
            nextCalled = true;
            return Task.FromResult(Result.Success());
        }

        Result response = await behavior.Handle(
            new PublicResultCommand(),
            Next,
            CancellationToken.None);
        Assert.True(response.IsSuccess);
        Assert.True(nextCalled);
    }
    private sealed record ProtectedResultRequest : IRequest<Result>, IAuthenticatedRequest;
    private sealed record ProtectedGenericResultRequest : IRequest<Result<int>>, IAuthenticatedRequest;
    private sealed record ProtectedStringRequest : IRequest<string>, IAuthenticatedRequest;
    private sealed record PublicResultCommand : IRequest<Result>;
    private sealed class FakeCurrentUser(bool isAuthenticated) : ICurrentUser
    {
        public bool IsAuthenticated { get; } = isAuthenticated;
        public UserId? UserId => null;
        public UserId GetRequiredUserId()
        {
            throw new UnauthorizedAccessException("Authenticated user id is required.");
        }
    }
}