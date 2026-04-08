using ApplicationLayer.Chat.Auth;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Services.ServerAuth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit.Microsoft.DependencyInjection;
using Xunit.Microsoft.DependencyInjection.Abstracts;

namespace ApplicationTests.Chat.Auth;

public sealed class ChatAuthServiceTestsFixture : TestBedFixture
{
    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddScoped(_ => new Mock<IUserRepository>())
            .AddScoped(_ => new Mock<IChatRepository>())
            .AddScoped(_ => new Mock<IServerRepository>())
            .AddScoped(sp => sp.GetRequiredService<Mock<IUserRepository>>().Object)
            .AddScoped(sp => sp.GetRequiredService<Mock<IChatRepository>>().Object)
            .AddScoped(sp => sp.GetRequiredService<Mock<IServerRepository>>().Object)
            .AddScoped<ServerAuthService>()
            .AddScoped<ChannelAuthService>()
            .AddScoped<IChatAuthService, ChatAuthService>();
    }

    protected override IEnumerable<TestAppSettings> GetTestAppSettings()
    {
        yield return new TestAppSettings { Filename = "appsettings.json", IsOptional = true };
    }

    protected override ValueTask DisposeAsyncCore() => ValueTask.CompletedTask;
}