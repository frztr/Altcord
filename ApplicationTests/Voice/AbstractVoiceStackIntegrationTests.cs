using System.Threading.Channels;
using ApplicationLayer.DomainEvents;
using ApplicationLayer.Socket.ChatMessageSentPublishing;
using ApplicationLayer.Socket.Group;
using ApplicationLayer.Voice;
using Domain;
using Domain.Events.Group;
using Domain.Repositories;
using Domain.Services.GroupManagement;
using Domain.Services.RoomCalling;
using Domain.Services.VoiceChannelConnection;
using Domain.Services.VoiceChatConnection;
using Domain.Services.VoiceConnection;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Voice;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Testing.DependencyInjection;
using Testing.Fixtures;
using Testing.Integration;

namespace ApplicationTests.Voice;

public abstract class AbstractVoiceStackIntegrationTests(VoiceStackFixture stack)
    : VoiceStackIntegrationTestBase(stack)
{
    protected override void ConfigureServices(IServiceCollection services, VoiceStackFixture fx)
    {
        services.AddPostgresAppDbContextForTests(fx.ConnectionString);
        services.AddInfrastructureMappingsForTests();
        services.AddInfrastructureRepositoriesForTests();
        services.AddAuthServicesForTests();
        services.AddApplicationMediatRForTests();
        services.AddCurrentUserForTests(isAuthenticated: true, userId: Guid.NewGuid());
        services.AddScoped<DomainEventCollector>();
        services.AddScoped<IDomainEventSink>(sp => sp.GetRequiredService<DomainEventCollector>());
        services.AddScoped<DomainEventSubscriberDispatcher>();
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(DomainEventDispatchBehavior<,>));
        services.AddSingleton(Channel.CreateUnbounded<ChatMessageNotification>());
        services.AddScoped<ISubscriber<GroupMemberAddedEvent>, GroupMemberAddedEventSubscriber>();
        services.AddOptions<LiveKitOptions>()
            .Configure(o =>
            {
                o.ApiKey = VoiceStackFixture.LiveKitApiKey;
                o.ApiSecret = VoiceStackFixture.LiveKitApiSecret;
                o.PublicUrl = fx.LiveKitPublicWsUrl;
            });
        services.AddSingleton<IVoiceConnectionOptions>(sp =>
            sp.GetRequiredService<IOptions<LiveKitOptions>>().Value);
        services.AddScoped<IVoiceChatRepository, VoiceChatRepository>();
        services.AddScoped<IVoiceTokenService, LiveKitVoiceTokenService>();
        services.AddScoped<VoiceConnectionService>();
        services.AddScoped<RoomCallingService>();
        services.AddScoped<VoiceChannelConnectionService>();
        services.AddScoped<VoiceChatConnectionService>();
        services.AddScoped<RoomDisconnectionContextFactory>();
        services.AddScoped<GroupManagementService>();
        services.AddScoped<ICallRepository, CallRepository>();
    }
}