using System.Text;
using System.Threading.Channels;
using Amazon.S3;
using ApplicationLayer;
using ApplicationLayer.Auth;
using ApplicationLayer.Auth.Abstractions;
using ApplicationLayer.Chat.Auth;
using ApplicationLayer.Chat.Services;
using ApplicationLayer.Common;
using ApplicationLayer.DomainEvents;
using ApplicationLayer.Files;
using ApplicationLayer.Server.Delete;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.ChatMessageSentPublishing;
using ApplicationLayer.Socket.Friends.Request;
using ApplicationLayer.Socket.Group;
using ApplicationLayer.Socket.Server.BroadcastJob;
using ApplicationLayer.Socket.Voice;
using ApplicationLayer.Users.GetInfo;
using ApplicationLayer.Users.Search;
using ApplicationLayer.Voice;
using Domain;
using Domain.Events.Chat;
using Domain.Events.Group;
using Domain.Events.Message;
using Domain.Events.Server;
using Domain.Events.TextChannel;
using Domain.Events.User;
using Domain.Events.VoiceChannel;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Services.ChannelManagement;
using Domain.Services.Chat;
using Domain.Services.Friendship;
using Domain.Services.GroupManagement;
using Domain.Services.InviteLink;
using Domain.Services.RoomCalling;
using Domain.Services.ServerAuth;
using Domain.Services.ServerManagement;
using Domain.Services.VoiceChannelConnection;
using Domain.Services.VoiceChatConnection;
using Domain.Services.VoiceConnection;
using DotNetEnv;
using Infrastructure.Auth;
using Infrastructure.Background;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Mapping;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Socket;
using Infrastructure.Socket.Chat;
using Infrastructure.Socket.Group;
using Infrastructure.Socket.Server;
using Infrastructure.Socket.Voice;
using Infrastructure.Storage;
using Infrastructure.Voice;
using MediatR;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApp.Middleware;
using WebApp.Socket;

Env.Load();

var builder = WebApplication.CreateBuilder(args);
string? dbHost = builder.Configuration["DB_HOST"];
string? dbPort = builder.Configuration["DB_PORT"];
string? dbName = builder.Configuration["DB_NAME"];
string? dbUser = builder.Configuration["DB_USER"];
string? dbPassword = builder.Configuration["DB_PASSWORD"];
string? connectionString = null;
if (!string.IsNullOrWhiteSpace(dbHost) &&
    !string.IsNullOrWhiteSpace(dbPort) &&
    !string.IsNullOrWhiteSpace(dbName) &&
    !string.IsNullOrWhiteSpace(dbUser) &&
    !string.IsNullOrWhiteSpace(dbPassword))
{
    connectionString = $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPassword};";
}
else
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? builder.Configuration["ConnectionStrings:DefaultConnection"];
}

if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("DB connection is missing.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddLogging();
builder.Services
    .AddOpenApi()
    .AddHttpContextAccessor()
    .AddScoped<ICurrentUser, HttpCurrentUser>()
    .AddAuthorization()
    .AddMediatR(cfg =>
        cfg.RegisterServicesFromAssemblyContaining<ApplicationAssemblyMarker>())
    .AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthenticatedCommandBehavior<,>));
builder.Services.AddSignalR();
builder.Services.AddScoped<UserMapper>();
builder.Services.AddScoped<ServerMapper>();
builder.Services.AddScoped<ChannelMapper>();
builder.Services.AddScoped<ClientMapper>();
builder.Services.AddScoped<DialogueMapper>();
builder.Services.AddScoped<GroupMapper>();
builder.Services.AddScoped<MessageMapper>();
builder.Services.AddScoped<CallMapper>();
builder.Services.AddScoped<InviteLinkMapper>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IServerRepository, ServerRepository>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<ITextChannelRepository, TextChannelRepository>();
builder.Services.AddScoped<IVoiceChannelRepository, VoiceChannelRepository>();
builder.Services.AddScoped<IUserCredentialsRepository, UserCredentialsRepository>();
builder.Services.AddScoped<IUserFriendReadService, UserRepository>();
builder.Services.AddScoped<IUserServersReadService, ServerRepository>();
builder.Services.AddScoped<IUserChatReadService, ChatRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IUserSearchReadService, UserRepository>();
builder.Services.AddScoped<FriendshipService>();
builder.Services.AddScoped<DomainEventCollector>();
builder.Services.AddScoped<IDomainEventSink>(sp => sp.GetRequiredService<DomainEventCollector>());
builder.Services.AddScoped<DomainEventSubscriberDispatcher>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(DomainEventDispatchBehavior<,>));
builder.Services.AddScoped<Domain.Services.IServerMembershipService, ServerRepository>();
builder.Services.AddScoped<ServerManagementService>();
builder.Services.AddScoped<ChannelManagementService>();
builder.Services.AddScoped<ServerAuthService>();
builder.Services.AddScoped<ChannelAuthService>();
builder.Services.AddScoped<VoiceChannelConnectionService>();
builder.Services.AddScoped<VoiceChatConnectionService>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<IServerMembershipUserIdBatchReader, ServerRepository>();
builder.Services.AddSingleton<IServerMembershipCleanupRunner, ServerMembershipCleanupRunner>();
builder.Services.AddScoped<ISubscriber<ServerDeletedEvent>, ServerDeletedMembershipCleanupSubscriber>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IChatAuthService, ChatAuthService>();
builder.Services.AddScoped<IChatTargetResolver, ChatTargetResolver>();
builder.Services.AddScoped<IInviteLinkRepository, InviteLinkRepository>();
builder.Services.AddScoped<InviteLinkService>();
builder.Services.AddSingleton(Channel.CreateUnbounded<ChatMessageNotification>());
builder.Services.AddSingleton<ISocketSessionService, InMemorySocketSessionService>();
builder.Services.AddSingleton<ISocketPushGateway, SignalRSocketPushGateway>();
builder.Services.AddHostedService<ChatSendDispatchWorker>();
builder.Services.AddScoped<IRecipientsResolver, RecipientsResolver>();
builder.Services.AddScoped<ISubscriber<ChatMessageSentEvent>, ChatMessageSentEventSubscriber>();
builder.Services.AddScoped<ISubscriber<FriendRequestStatusChanged>, FriendRequestStatusChangedSubscriber>();
builder.Services.AddSingleton(Channel.CreateUnbounded<ServerBroadcastJob>());
builder.Services.AddHostedService<ServerBroadcastWorker>();
builder.Services.AddScoped<ISubscriber<ChannelCreatedEvent>, ChannelCreatedEventSubscriber>();
builder.Services.AddScoped<ISubscriber<ChannelDeletedEvent>, ChannelDeletedEventSubscriber>();
builder.Services.AddScoped<ISubscriber<UserJoinedServerEvent>, UserJoinedServerEventSubscriber>();
builder.Services.AddSingleton(Channel.CreateUnbounded<ChatMessageDeletedNotification>());
builder.Services.AddHostedService<ChatMessageDeletedDispatchWorker>();
builder.Services.AddScoped<ISubscriber<MessageDeletedEvent>, MessageDeletedEventSubscriber>();
builder.Services.AddScoped<ISubscriber<UserLeftServerEvent>, UserLeftServerEventSubscriber>();
builder.Services.AddScoped<ISubscriber<GroupCreatedEvent>, GroupCreatedEventSubscriber>();
builder.Services.AddScoped<RoomDisconnectionContextFactory>();
builder.Services.AddScoped<ISubscriber<GroupMemberLeftEvent>, GroupMemberLeftEventSubscriber>();
builder.Services.AddScoped<GroupManagementService>();
builder.Services.AddScoped<ICallRepository, CallRepository>();
builder.Services.AddScoped<RoomCallingService>();
builder.Services.AddScoped<ISubscriber<GroupMemberAddedEvent>, GroupMemberAddedEventSubscriber>();
builder.Services.AddScoped<IVoiceTokenService, LiveKitVoiceTokenService>();
builder.Services.AddScoped<VoiceConnectionService>();
builder.Services.AddScoped<IVoiceChatRepository, VoiceChatRepository>();
builder.Services.AddScoped<ISubscriber<VoiceChatConnectionStateEvent>, VoiceChatConnectionStateEventSubscriber>();
builder.Services.AddScoped<IVoiceParticipantControlService, LiveKitVoiceParticipantControlService>();
builder.Services.AddSingleton(Channel.CreateUnbounded<VoiceChatConnectionStateNotification>());
builder.Services.AddHostedService<VoiceChatConnectionStateDispatchWorker>();

const string corsPolicy = "cors";
string rawOrigins = builder.Configuration["CORS_ALLOW_ORIGINS"] ?? string.Empty;
string[] allowedOrigins = rawOrigins
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
builder.Services.AddCors(options => options.AddPolicy(
    corsPolicy, policy =>
    {
        if (allowedOrigins.Length == 0)
            throw new InvalidOperationException("CORS_ALLOW_ORIGINS is required.");

        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    }));

builder.Services
    .AddOptions<JwtOptions>()
    .Configure<IConfiguration>((o, cfg) =>
    {
        cfg.GetSection("Jwt").Bind(o);
        if (!string.IsNullOrWhiteSpace(cfg["JWT_ISSUER"]))
            o.Issuer = cfg["JWT_ISSUER"]!;
        if (!string.IsNullOrWhiteSpace(cfg["JWT_AUDIENCE"]))
            o.Audience = cfg["JWT_AUDIENCE"]!;
        if (!string.IsNullOrWhiteSpace(cfg["JWT_KEY"]))
            o.Key = cfg["JWT_KEY"]!;
        if (!string.IsNullOrWhiteSpace(cfg["JWT_ACCESS_TOKEN_MINUTES"]))
            o.AccessTokenMinutes = Int32.Parse(cfg["JWT_ACCESS_TOKEN_MINUTES"]!);
        if (!string.IsNullOrWhiteSpace(cfg["JWT_REFRESH_TOKEN_DAYS"]))
            o.RefreshTokenDays = Int32.Parse(cfg["JWT_REFRESH_TOKEN_DAYS"]!);
    })
    .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer), "JWT_ISSUER is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), "JWT_AUDIENCE is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Key) && o.Key.Length >= 32,
        "JWT_KEY is required and must be >= 32 chars")
    .ValidateOnStart();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((options, jwtAccessor) =>
    {
        JwtOptions jwt = jwtAccessor.Value;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = jwt.AccessTokenMinutes > 0,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Query["access_token"];
                if (!string.IsNullOrWhiteSpace(token))
                    context.Token = token;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddOptions<MinioStorageOptions>()
    .Configure<IConfiguration>((o, cfg) =>
    {
        o.Endpoint = cfg["MINIO_ENDPOINT"];
        o.AccessKey = cfg["MINIO_ACCESS_KEY"];
        o.SecretKey = cfg["MINIO_SECRET_KEY"];
        o.Bucket = cfg["MINIO_BUCKET"];
        o.Region = cfg["MINIO_REGION"];
        o.PublicBaseUrl = cfg["MINIO_PUBLIC_BASE_URL"] ?? "";
        if (bool.TryParse(cfg["MINIO_FORCE_PATH_STYLE"], out bool fps))
            o.ForcePathStyle = fps;
        if (long.TryParse(cfg["MINIO_MAX_FILE_BYTES"], out long maxBytes) && maxBytes > 0)
            o.MaxFileBytes = maxBytes;
        if (int.TryParse(cfg["MINIO_PRESIGNED_TTL_SECONDS"], out int presignedTtlSeconds) && presignedTtlSeconds > 0)
            o.PresignedTtlSeconds = presignedTtlSeconds;
    })
    .Validate(o => !string.IsNullOrWhiteSpace(o.Endpoint), "MINIO_ENDPOINT is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.AccessKey), "MINIO_ACCESS_KEY is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.SecretKey), "MINIO_SECRET_KEY is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Bucket), "MINIO_BUCKET is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Region), "MINIO_REGION is required")
    .ValidateOnStart();

builder.Services.AddOptions<FormOptions>()
    .Configure<IOptions<MinioStorageOptions>>((form, minio) =>
    {
        form.MultipartBodyLengthLimit = minio.Value.MaxFileBytes;
    });

builder.Services.AddOptions<KestrelServerOptions>()
    .Configure<IOptions<MinioStorageOptions>>((kestrel, minio) =>
    {
        kestrel.Limits.MaxRequestBodySize = minio.Value.MaxFileBytes;
    });

builder.Services
    .AddOptions<LiveKitOptions>()
    .Configure<IConfiguration>((o, cfg) =>
    {
        o.ApiKey = cfg["LIVEKIT_API_KEY"];
        o.ApiSecret = cfg["LIVEKIT_API_SECRET"];
        o.PublicUrl = cfg["LIVEKIT_URL"];
    })
    .Validate(o => !string.IsNullOrWhiteSpace(o.ApiKey), "LIVEKIT_API_KEY is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.ApiSecret), "LIVEKIT_API_SECRET is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.PublicUrl), "LIVEKIT_URL is required")
    .ValidateOnStart();

builder.Services.AddSingleton<IAmazonS3>(sp =>
{
    var opts = sp.GetRequiredService<IOptions<MinioStorageOptions>>().Value;
    return MinioS3ClientFactory.Create(opts, opts.Endpoint);
});

builder.Services.AddSingleton<IVoiceConnectionOptions>(sp =>
    sp.GetRequiredService<IOptions<LiveKitOptions>>().Value);

builder.Services.AddScoped<IFileUrlSigner>(sp =>
{
    var opts = sp.GetRequiredService<IOptions<MinioStorageOptions>>().Value;
    var signingClient = MinioS3ClientFactory.Create(opts, opts.EffectiveSigningEndpoint);
    return new MinioFileUrlSigner(signingClient, sp.GetRequiredService<IOptions<MinioStorageOptions>>());
});

builder.Services.AddScoped<IFileStorage, MinioFileStorage>();

builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseCors(corsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<SocketConnectHub>("/hubs/socketConnect");
app.Run();