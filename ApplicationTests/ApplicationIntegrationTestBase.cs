using System.Threading.Channels;
using ApplicationLayer.Chat.Auth;
using ApplicationLayer.Chat.Services;
using ApplicationLayer.DomainEvents;
using ApplicationLayer.Files;
using ApplicationLayer.Server.Delete;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.ChatMessageSentPublishing;
using ApplicationLayer.Socket.Friends.Request;
using ApplicationLayer.Socket.Group;
using ApplicationLayer.Socket.Server.BroadcastJob;
using ApplicationLayer.Socket.Voice;
using ApplicationTests.Socket;
using Domain;
using Domain.Events.Chat;
using Domain.Events.Group;
using Domain.Events.Message;
using Domain.Events.Server;
using Domain.Events.TextChannel;
using Domain.Events.User;
using Domain.Events.VoiceChannel;
using Domain.Repositories;
using Domain.Services.GroupManagement;
using Domain.Services.RoomCalling;
using Infrastructure.Background;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Socket;
using Infrastructure.Socket.Server;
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
        services.AddScoped<DomainEventCollector>();
        services.AddScoped<IDomainEventSink>(sp => sp.GetRequiredService<DomainEventCollector>());
        services.AddScoped<DomainEventSubscriberDispatcher>();
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(DomainEventDispatchBehavior<,>));
        services.AddSingleton<ServerMembershipCleanupRunner>();
        services.AddSingleton<IServerMembershipCleanupRunner>(sp =>
            sp.GetRequiredService<ServerMembershipCleanupRunner>());
        services.AddScoped<ISubscriber<ServerDeletedEvent>, ServerDeletedMembershipCleanupSubscriber>();
        services.AddScoped<IChatAuthService, ChatAuthService>();
        services.AddScoped<IChatTargetResolver, ChatTargetResolver>();
        services.AddScoped<IFileUrlSigner, TestFileUrlSigner>();
        services.AddSingleton(Channel.CreateUnbounded<ChatMessageNotification>());
        services.AddScoped<IRecipientsResolver, RecipientsResolver>();
        services.AddScoped<ISubscriber<ChatMessageSentEvent>, ChatMessageSentEventSubscriber>();
        services.AddSingleton<ISocketSessionService, InMemorySocketSessionService>();
        services.AddScoped<ISubscriber<FriendRequestStatusChanged>, FriendRequestStatusChangedSubscriber>();
        services.AddSingleton<CapturingSocketPushGateway>();
        services.AddSingleton<ISocketPushGateway>(sp => sp.GetRequiredService<CapturingSocketPushGateway>());
        services.AddScoped<ISubscriber<ChannelDeletedEvent>, ChannelDeletedEventSubscriber>();
        services.AddSingleton(Channel.CreateUnbounded<ServerBroadcastJob>());
        services.AddScoped<ISubscriber<ChannelCreatedEvent>, ChannelCreatedEventSubscriber>();
        services.AddScoped<ISubscriber<UserJoinedServerEvent>, UserJoinedServerEventSubscriber>();
        services.AddSingleton(Channel.CreateUnbounded<ChatMessageDeletedNotification>());
        services.AddScoped<ISubscriber<MessageDeletedEvent>, MessageDeletedEventSubscriber>();
        services.AddScoped<ISubscriber<UserLeftServerEvent>, UserLeftServerEventSubscriber>();
        services.AddScoped<RoomCallingService>();
        services.AddScoped<GroupManagementService>();
        services.AddScoped<RoomDisconnectionContextFactory>();
        services.AddScoped<ICallRepository, CallRepository>();
        services.AddScoped<ISubscriber<GroupMemberAddedEvent>, GroupMemberAddedEventSubscriber>();
        services.AddScoped<ISubscriber<VoiceChatConnectionStateEvent>, VoiceChatConnectionStateEventSubscriber>();
        services.AddSingleton(Channel.CreateUnbounded<VoiceChatConnectionStateNotification>());
        services.AddVoiceIntegrationServices();
        
    }

    private sealed class TestFileUrlSigner : IFileUrlSigner
    {
        public Task<string> GetReadUrlAsync(string objectKey, CancellationToken ct)
            => Task.FromResult($"signed://{objectKey}");
    }

    protected override ValueTask OnInitializedAsync()
    {
        Mediator = GetService<IMediator>();
        return ValueTask.CompletedTask;
    }

    protected AppDbContext Db => DbContext;
}