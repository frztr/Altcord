using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Testing.DependencyInjection;
using Testing.Fixtures;
using Testing.Integration;

namespace InfrastructureTests.Tests;

public abstract class RepositoryTestBase(PostgresFixture postgresFixture) : PostgresIntegrationTestBase(postgresFixture)
{
    protected override void ConfigureServices(IServiceCollection services, PostgresFixture fixture)
    {
        services.AddPostgresAppDbContextForTests(fixture.ConnectionString);
        services.AddInfrastructureMappingsForTests();
        services.AddInfrastructureRepositoriesForTests();
        services.AddScoped<IClientRepository, Infrastructure.Persistence.Repositories.ClientRepository>();
        services.AddScoped<ICallRepository, Infrastructure.Persistence.Repositories.CallRepository>();
        services.AddScoped<IMessageRepository, Infrastructure.Persistence.Repositories.MessageRepository>();
    }

    protected T Get<T>() where T : notnull
    {
        return GetService<T>();
    }

    protected User SeedUser(string name = "tester")
    {
        IUserRepository repository = Get<IUserRepository>();
        UserId id = repository.GetNextId();
        User user = User.Create(id, name, string.Empty).Value;
        repository.Add(user);
        return user;
    }

    protected Server SeedServer(UserId owner, string serverName = "server")
    {
        IServerRepository repository = Get<IServerRepository>();
        ServerId id = repository.GetNextId();
        Server server = Server.Create(id, owner, serverName).Value;
        repository.Add(server);
        return server;
    }
}