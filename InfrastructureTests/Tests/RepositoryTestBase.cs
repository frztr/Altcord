using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Mapping;
using Infrastructure.Persistence.Repositories;
using InfrastructureTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace InfrastructureTests.Tests;

[Collection(nameof(PostgresCollection))]
public abstract class RepositoryTestBase : IAsyncLifetime
{
    private readonly PostgresFixture _postgresFixture;
    private ServiceProvider? _rootProvider;
    private AsyncServiceScope _scope;
    private IDbContextTransaction? _transaction;
    protected AppDbContext Db { get; private set; } = null!;
    protected RepositoryTestBase(PostgresFixture postgresFixture) => _postgresFixture = postgresFixture;

    private void InitServices(ServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(_postgresFixture.ConnectionString))
            .AddScoped<CallMapper>()
            .AddScoped<DialogueMapper>()
            .AddScoped<GroupMapper>()
            .AddScoped<MessageMapper>()
            .AddScoped<ClientMapper>()
            .AddScoped<UserMapper>()
            .AddScoped<ServerMapper>()
            .AddScoped<ChannelMapper>()
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IServerRepository, ServerRepository>()
            .AddScoped<ITextChannelRepository, TextChannelRepository>()
            .AddScoped<IVoiceChannelRepository, VoiceChannelRepository>()
            .AddScoped<IClientRepository, ClientRepository>()
            .AddScoped<IRoomRepository, RoomRepository>()
            .AddScoped<ICallRepository, CallRepository>()
            .AddScoped<IMessageRepository, MessageRepository>()
            .AddScoped<IChatRepository, ChatRepository>();
    }

    public async ValueTask InitializeAsync()
    {
        var services = new ServiceCollection();
        InitServices(services);
        _rootProvider = services.BuildServiceProvider();
        _scope = _rootProvider.CreateAsyncScope();
        Db = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
        _transaction = await Db.Database.BeginTransactionAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
            await _transaction.RollbackAsync();
        await _scope.DisposeAsync();
        _rootProvider?.Dispose();
    }

    protected T Get<T>() where T : notnull => _scope.ServiceProvider.GetRequiredService<T>();

    protected User SeedUser(string name = "tester")
    {
        var repo = Get<IUserRepository>();
        var id = repo.GetNextId();
        var user = User.Create(id, name, "").Value;
        repo.Add(user);
        return user;
    }

    protected Server SeedServer(UserId owner, string serverName = "server")
    {
        var repo = Get<IServerRepository>();
        var id = repo.GetNextId();
        var server = Server.Create(id, owner, serverName).Value;
        repo.Add(server);
        return server;
    }
}