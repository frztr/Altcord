using ApplicationLayer;
using ApplicationLayer.Auth;
using ApplicationLayer.Auth.Abstractions;
using ApplicationLayer.Common;
using ApplicationLayer.Users.GetInfo;
using ApplicationLayer.Users.Search;
using ApplicationLayer.Voice;
using Domain.Entities.VoiceChat;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Services.ChannelManagement;
using Domain.Services.Chat;
using Domain.Services.Friendship;
using Domain.Services.InviteLink;
using Domain.Services.ServerAuth;
using Domain.Services.ServerManagement;
using Domain.Services.VoiceChannelConnection;
using Domain.Services.VoiceChatConnection;
using Domain.Services.VoiceConnection;
using Domain.Utils;
using Infrastructure.Auth;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Mapping;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Voice;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Testing.DependencyInjection;

public static class TestServiceCollectionExtensions
{
    public static IServiceCollection AddPostgresAppDbContextForTests(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }

    public static IServiceCollection AddInfrastructureMappingsForTests(this IServiceCollection services)
    {
        services.AddScoped<UserMapper>();
        services.AddScoped<ServerMapper>();
        services.AddScoped<ChannelMapper>();
        services.AddScoped<ClientMapper>();
        services.AddScoped<DialogueMapper>();
        services.AddScoped<GroupMapper>();
        services.AddScoped<MessageMapper>();
        services.AddScoped<CallMapper>();
        services.AddScoped<InviteLinkMapper>();
        return services;
    }

    public static IServiceCollection AddInfrastructureRepositoriesForTests(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IServerRepository, ServerRepository>();
        services.AddScoped<IChatRepository, ChatRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<ITextChannelRepository, TextChannelRepository>();
        services.AddScoped<IVoiceChannelRepository, VoiceChannelRepository>();
        services.AddScoped<IVoiceChatRepository, VoiceChatRepository>();
        services.AddScoped<IUserCredentialsRepository, UserCredentialsRepository>();
        services.AddScoped<IUserFriendReadService, UserRepository>();
        services.AddScoped<IUserServersReadService, ServerRepository>();
        services.AddScoped<IUserChatReadService, ChatRepository>();
        services.AddScoped<IUserSearchReadService, UserRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<FriendshipService>();
        services.AddScoped<Domain.Services.IServerMembershipService, ServerRepository>();
        services.AddScoped<ServerManagementService>();
        services.AddScoped<ChannelManagementService>();
        services.AddScoped<ServerAuthService>();
        services.AddScoped<ChatService>();
        services.AddScoped<VoiceChannelConnectionService>();
        services.AddScoped<ChannelAuthService>();
        services.AddScoped<VoiceChatConnectionService>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IServerMembershipUserIdBatchReader, ServerRepository>();
        services.AddScoped<IInviteLinkRepository, InviteLinkRepository>();
        services.AddScoped<InviteLinkService>();
        services.AddScoped<IVoiceParticipantControlService, LiveKitVoiceParticipantControlService>();
        return services;
    }

    public static IServiceCollection AddAuthServicesForTests(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, JwtTokenService>();
        return services;
    }

    public static IServiceCollection AddApplicationMediatRForTests(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<ApplicationAssemblyMarker>());
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthenticatedCommandBehavior<,>));
        return services;
    }

    public static IServiceCollection AddCurrentUserForTests(
        this IServiceCollection services,
        bool isAuthenticated,
        Guid? userId = null)
    {
        services.AddScoped<ICurrentUser>(_ =>
            new TestCurrentUser(isAuthenticated, userId));
        return services;
    }

    private sealed class TestCurrentUser : ICurrentUser
    {
        private readonly Domain.Aggregates.User.UserId? currentUserId;

        public TestCurrentUser(bool isAuthenticated, Guid? userId)
        {
            IsAuthenticated = isAuthenticated;
            if (userId.HasValue)
            {
                currentUserId = new Domain.Aggregates.User.UserId(userId.Value);
            }
        }

        public bool IsAuthenticated { get; }
        public Domain.Aggregates.User.UserId? UserId => currentUserId;

        public Domain.Aggregates.User.UserId GetRequiredUserId()
        {
            return UserId ?? throw new UnauthorizedAccessException("Authenticated user id is required.");
        }
    }
    
    
    public sealed class RecordingVoiceParticipantControlService : IVoiceParticipantControlService
    {
        public List<(Guid VoiceChatId, string Identity)> Calls { get; } = [];
        public Task<Result> RemoveParticipant(
            IVoiceChatId voiceChatId,
            string participantIdentity,
            CancellationToken ct)
        {
            Calls.Add((voiceChatId.Value, participantIdentity));
            return Task.FromResult(Result.Success());
        }
    }
    
    public static IServiceCollection AddVoiceIntegrationServices(this IServiceCollection services)
    {
        services.AddOptions<LiveKitOptions>()
            .Configure(o =>
            {
                o.ApiKey = "devkey";
                o.ApiSecret = "0123456789012345678901234567890123456789";
                o.PublicUrl = "ws://127.0.0.1:7880";
            });
        services.AddSingleton<IVoiceConnectionOptions>(sp =>
            sp.GetRequiredService<IOptions<LiveKitOptions>>().Value);
        services.AddScoped<IVoiceChatRepository, VoiceChatRepository>();
        services.AddScoped<IVoiceTokenService, LiveKitVoiceTokenService>();
        services.AddScoped<VoiceConnectionService>();
        services.AddSingleton<RecordingVoiceParticipantControlService>();
        services.AddScoped<IVoiceParticipantControlService>(sp =>
            sp.GetRequiredService<RecordingVoiceParticipantControlService>());
        return services;
    }
}