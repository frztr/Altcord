using Infrastructure.Persistence;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Testing.DependencyInjection;
using Testing.Fixtures;
using Testing.Integration;

namespace ApplicationTests;

public abstract class ApplicationIntegrationTestBase(PostgresFixture postgresFixture)
    : PostgresIntegrationTestBase(postgresFixture)
{
    protected IMediator Mediator { get; private set; } = null!;

    protected override void ConfigureServices(IServiceCollection services, PostgresFixture fixture)
    {
        services.AddPostgresAppDbContextForTests(fixture.ConnectionString);
        services.AddInfrastructureMappingsForTests();
        services.AddInfrastructureRepositoriesForTests();
        services.AddAuthServicesForTests();
        services.AddApplicationMediatRForTests();
        services.AddCurrentUserForTests(isAuthenticated: true, userId: Guid.NewGuid());
    }

    protected override ValueTask OnInitializedAsync()
    {
        Mediator = GetService<IMediator>();
        return ValueTask.CompletedTask;
    }

    protected AppDbContext Db => DbContext;
}