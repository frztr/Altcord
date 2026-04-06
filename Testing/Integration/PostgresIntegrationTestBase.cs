using Infrastructure.Auth;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Testing.Fixtures;

namespace Testing.Integration;

[Collection("PostgresCollection")]
public abstract class PostgresIntegrationTestBase(PostgresFixture postgresFixture) : IAsyncLifetime
{
    private ServiceProvider? rootProvider;
    private AsyncServiceScope scope;
    private IDbContextTransaction? transaction;
    protected AppDbContext DbContext { get; private set; } = null!;

    protected virtual bool UseDatabaseTransaction => true;

    public async ValueTask InitializeAsync()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddLogging();
        services.Configure<JwtOptions>(o =>
        {
            o.Issuer = "TestIssuer";
            o.Audience = "TestAudience";
            o.Key = "01234567890123456789012345678901";
            o.AccessTokenMinutes = 30;
            o.RefreshTokenDays = 14;
        });
        ConfigureServices(services, postgresFixture);
        rootProvider = services.BuildServiceProvider();
        scope = rootProvider.CreateAsyncScope();
        DbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (UseDatabaseTransaction)
            transaction = await DbContext.Database.BeginTransactionAsync();
        await OnInitializedAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (transaction is not null)
        {
            await transaction.RollbackAsync();
        }

        await OnDisposingAsync();
        await scope.DisposeAsync();
        if (rootProvider is not null)
        {
            rootProvider.Dispose();
        }
    }

    protected T GetService<T>() where T : notnull
    {
        return scope.ServiceProvider.GetRequiredService<T>();
    }

    protected abstract void ConfigureServices(IServiceCollection services, PostgresFixture fixture);

    protected virtual ValueTask OnInitializedAsync()
    {
        return ValueTask.CompletedTask;
    }

    protected virtual ValueTask OnDisposingAsync()
    {
        return ValueTask.CompletedTask;
    }
}