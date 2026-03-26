using Domain.Repositories;
using Domain.Services;
using Domain.Services.ChannelAuth;
using Domain.Services.ChannelManagement;
using Domain.Services.Chat;
using Domain.Services.Friendship;
using Domain.Services.RoomCalling;
using Domain.Services.ServerAuth;
using Domain.Services.ServerManagement;
using Domain.Services.VoiceChannelConnection;
using Domain.Services.VoiceChatConnectionService;
using Domain.Services.VoiceConnection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit.Microsoft.DependencyInjection;
using Xunit.Microsoft.DependencyInjection.Abstracts;

namespace DomainTests;

public class TestFixture : TestBedFixture
{
    protected override void AddServices(IServiceCollection services, IConfiguration configuration) => services
        .AddScoped<Mock<ITextChannelRepository>>(_ => new Mock<ITextChannelRepository>())
        .AddScoped<Mock<IUserRepository>>(_ => new Mock<IUserRepository>())
        .AddScoped<Mock<IServerRepository>>(_ => new Mock<IServerRepository>())
        .AddScoped<Mock<IVoiceChannelRepository>>(_ => new Mock<IVoiceChannelRepository>())
        .AddScoped<Mock<IServerMembershipService>>(_ => new Mock<IServerMembershipService>())
        .AddScoped<Mock<IVoiceChatRepository>>(_ => new Mock<IVoiceChatRepository>())
        .AddScoped<Mock<IClientRepository>>(_ => new Mock<IClientRepository>())
        .AddScoped<IUserRepository>(sp => sp.GetRequiredService<Mock<IUserRepository>>().Object)
        .AddScoped<IServerRepository>(sp => sp.GetRequiredService<Mock<IServerRepository>>().Object)
        .AddScoped<ITextChannelRepository>(sp => sp.GetRequiredService<Mock<ITextChannelRepository>>().Object)
        .AddScoped<IVoiceChannelRepository>(sp => sp.GetRequiredService<Mock<IVoiceChannelRepository>>().Object)
        .AddScoped<IVoiceChatRepository>(sp => sp.GetRequiredService<Mock<IVoiceChatRepository>>().Object)
        .AddScoped<IClientRepository>(sp => sp.GetRequiredService<Mock<IClientRepository>>().Object)
        .AddScoped<IServerMembershipService>(sp => sp.GetRequiredService<Mock<IServerMembershipService>>().Object)
        .AddScoped<VoiceConnectionService>()
        .AddScoped<RoomCallingService>()
        .AddScoped<VoiceChannelConnectionService>()
        .AddScoped<VoiceChatConnectionService>()
        .AddScoped<ServerAuthService>()
        .AddScoped<ChannelAuthService>()
        .AddScoped<ChatService>()
        .AddScoped<ChannelManagementService>()
        .AddScoped<FriendshipService>()
        .AddScoped<RoomCallingService>()
        .AddScoped<ServerManagementService>();

    protected override ValueTask DisposeAsyncCore() => new();

    protected override IEnumerable<TestAppSettings> GetTestAppSettings()
    {
        yield return new() { Filename = "appsettings.json", IsOptional = true };
    }
}