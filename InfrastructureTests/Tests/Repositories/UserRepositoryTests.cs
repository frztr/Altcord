using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using InfrastructureTests.Fixtures;

namespace InfrastructureTests.Tests.Repositories;

public sealed class UserRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private IUserRepository UserRepository => Get<IUserRepository>();

    [Fact]
    public void GetNextIdReturnsDistinctValues() =>
        Assert.NotEqual(UserRepository.GetNextId().Value, UserRepository.GetNextId().Value);

    [Fact]
    public void AddThenFindByIdRoundTrips()
    {
        UserId id = UserRepository.GetNextId();
        User user = User.Create(id, "alice", "").Value;
        UserRepository.Add(user);
        User? loaded = UserRepository.FindById(id);
        Assert.NotNull(loaded);
        Assert.Equal("alice", loaded!.Name);
    }

    [Fact]
    public void GetByIdReturnsSameAsPersisted()
    {
        var user = User.Create(UserRepository.GetNextId(), "g", "").Value;
        UserRepository.Add(user);
        Assert.Equal(user.Name, UserRepository.GetById(user.Id).Name);
    }

    [Fact]
    public void FindByIdUnknownReturnsNull() =>
        Assert.Null(UserRepository.FindById(new UserId(Guid.NewGuid())));

    [Fact]
    public void GetByIdUnknownThrowsEntityNotFoundException()
    {
        EntityNotFoundException ex =
            Assert.Throws<EntityNotFoundException>(() => UserRepository.GetById(new UserId(Guid.NewGuid())));
        Assert.Equal(typeof(User), ex.EntityType);
    }

    [Fact]
    public void GetAllByIdEmptyReturnsEmpty() =>
        Assert.Empty(UserRepository.GetAllById([]));

    [Fact]
    public void GetAllByIdReturnsMatchingUsers()
    {
        User a = User.Create(UserRepository.GetNextId(), "a", "").Value;
        User b = User.Create(UserRepository.GetNextId(), "b", "").Value;
        UserRepository.Add(a);
        UserRepository.Add(b);
        List<string> names = UserRepository.GetAllById([a.Id, b.Id])
            .Select(u => u.Name)
            .OrderBy(x => x).ToList();
        Assert.Equal(["a", "b"], names);
    }

    [Fact]
    public void SaveUpdatesName()
    {
        User user = User.Create(UserRepository.GetNextId(), "bob", "").Value;
        UserRepository.Add(user);
        Assert.True(user.SetName("robert").IsSuccess);
        UserRepository.Save(user);
        Assert.Equal("robert", UserRepository.GetById(user.Id).Name);
    }

    [Fact]
    public void SaveUnknownThrows() =>
        Assert.Throws<EntityNotFoundException>(() =>
            UserRepository.Save(User.Create(new UserId(Guid.NewGuid()), "n", "").Value));

    [Fact]
    public void DeleteRemovesUser()
    {
        User user = User.Create(UserRepository.GetNextId(), "del", "").Value;
        UserRepository.Add(user);
        Assert.NotNull(UserRepository.FindById(user.Id));
        UserRepository.Delete(user);
        Assert.Null(UserRepository.FindById(user.Id));
    }

    [Fact]
    public void DeleteMissingIsNoop() =>
        UserRepository.Delete(User.Create(new UserId(Guid.NewGuid()), "x", "").Value);
}