using System.Text;
using ApplicationLayer;
using ApplicationLayer.Auth;
using ApplicationLayer.Auth.Abstractions;
using ApplicationLayer.Common;
using ApplicationLayer.DomainEvents;
using ApplicationLayer.Server.Delete;
using ApplicationLayer.Users.GetInfo;
using ApplicationLayer.Users.Search;
using Domain;
using Domain.Events.Server;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Services.ChannelManagement;
using Domain.Services.Chat;
using Domain.Services.Friendship;
using Domain.Services.ServerAuth;
using Domain.Services.ServerManagement;
using Domain.Services.VoiceChannelConnection;
using Domain.Services.VoiceChatConnection;
using Infrastructure.Auth;
using Infrastructure.Background;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Mapping;
using Infrastructure.Persistence.Repositories;
using MediatR;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApp.Middleware;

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
    .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer), "JWT_ISSUER or Jwt:Issuer is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), "JWT_AUDIENCE or Jwt:Audience is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Key) && o.Key.Length >= 32,
        "JWT_KEY or Jwt:Key is required and must be >= 32 chars")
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
            ValidateLifetime = true,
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
app.Run();