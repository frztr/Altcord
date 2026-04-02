using ApplicationLayer.Users.Search;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Users.Search;

public sealed class SearchUsersQueryIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorReturnsFailureForWhitespaceUsername()
    {
        SearchUsersQuery query = new("   ", 0, 10);
        var result = await Mediator.Send(query, TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Username is required.", result.Error);
    }

    [Fact]
    public async Task MediatorTrimsUsernameAndFindsUsers()
    {
        DbContext.Users.AddRange(
            new UserEntity
                { Id = new Domain.Aggregates.User.UserId(Guid.NewGuid()), Name = "alice", Avatar = string.Empty },
            new UserEntity
                { Id = new Domain.Aggregates.User.UserId(Guid.NewGuid()), Name = "alice_2", Avatar = string.Empty },
            new UserEntity
                { Id = new Domain.Aggregates.User.UserId(Guid.NewGuid()), Name = "bob", Avatar = string.Empty }
        );
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        SearchUsersQuery query = new("  alice  ", 0, 10);
        var result = await Mediator.Send(query, TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Total);
        Assert.Equal(2, result.Value.Items.Count);
        Assert.All(result.Value.Items, u => Assert.Contains("alice", u.Name));
    }

    [Fact]
    public async Task MediatorAppliesPaginationAndReturnsTotal()
    {
        DbContext.Users.AddRange(
            new UserEntity
                { Id = new Domain.Aggregates.User.UserId(Guid.NewGuid()), Name = "john_1", Avatar = string.Empty },
            new UserEntity
                { Id = new Domain.Aggregates.User.UserId(Guid.NewGuid()), Name = "john_2", Avatar = string.Empty },
            new UserEntity
                { Id = new Domain.Aggregates.User.UserId(Guid.NewGuid()), Name = "john_3", Avatar = string.Empty },
            new UserEntity
                { Id = new Domain.Aggregates.User.UserId(Guid.NewGuid()), Name = "other", Avatar = string.Empty }
        );
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        SearchUsersQuery query = new("john", 1, 1);
        var result = await Mediator.Send(query, TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Value.Total);
        Assert.Single(result.Value.Items);
    }

    [Fact]
    public async Task MediatorReturnsEmptyItemsWhenNoMatches()
    {
        DbContext.Users.Add(new UserEntity
        {
            Id = new Domain.Aggregates.User.UserId(Guid.NewGuid()),
            Name = "alice",
            Avatar = string.Empty
        });
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        SearchUsersQuery query = new("zzz", 0, 10);
        var result = await Mediator.Send(query, TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value.Total);
        Assert.Empty(result.Value.Items);
    }
}