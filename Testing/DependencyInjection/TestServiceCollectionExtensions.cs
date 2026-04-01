using ApplicationLayer;
using ApplicationLayer.Auth;
using ApplicationLayer.Auth.Abstractions;
using ApplicationLayer.Common;
using Infrastructure.Auth;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Mapping;
using Infrastructure.Persistence.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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
        return services;
    }
    public static IServiceCollection AddInfrastructureRepositoriesForTests(this IServiceCollection services)
    {
        services.AddScoped<Domain.Repositories.IUserRepository, UserRepository>();
        services.AddScoped<Domain.Repositories.IServerRepository, ServerRepository>();
        services.AddScoped<Domain.Repositories.IChatRepository, ChatRepository>();
        services.AddScoped<Domain.Repositories.IRoomRepository, RoomRepository>();
        services.AddScoped<Domain.Repositories.ITextChannelRepository, TextChannelRepository>();
        services.AddScoped<Domain.Repositories.IVoiceChannelRepository, VoiceChannelRepository>();
        services.AddScoped<IUserCredentialsRepository, UserCredentialsRepository>();
        services.AddScoped<ApplicationLayer.Users.GetInfo.IUserFriendReadService, UserRepository>();
        services.AddScoped<ApplicationLayer.Users.GetInfo.IUserServersReadService, ServerRepository>();
        services.AddScoped<ApplicationLayer.Users.GetInfo.IUserChatReadService, ChatRepository>();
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
}