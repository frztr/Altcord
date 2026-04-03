using ApplicationLayer.Auth;
using ApplicationLayer.Server.Create;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Servers;

public sealed class CreateServerCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorCreatesServerAndMembership()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedServerDto> result = await Mediator.Send(
            new CreateServerCommand("My Guild"),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal("My Guild", result.Value.Name);
        IServerRepository serverRepo = GetService<IServerRepository>();
        Server? server = serverRepo.FindById(new ServerId(result.Value.Id));
        Assert.NotNull(server);
        Assert.Equal(userId, server.Owner);
        IUserRepository userRepo = GetService<IUserRepository>();
        User? user = userRepo.FindById(userId);
        Assert.NotNull(user);
        Assert.Contains(server!.Id, user!.Servers);
    }
    [Fact]
    public async Task MediatorReturnsFailureWhenNameInvalid()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedServerDto> result = await Mediator.Send(
            new CreateServerCommand("   "),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
    }
    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new CreateServerCommand("Guild"), TestContext.Current.CancellationToken));
    }
}