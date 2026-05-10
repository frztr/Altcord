using System.Net.Sockets;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Testing.Fixtures;

public sealed class VoiceStackFixture : IAsyncLifetime
{
    public const string LiveKitApiKey = "lk_test_key";
    public const string LiveKitApiSecret = "0123456789012345678901234567890123456789012345678901234567890123";
    private readonly PostgreSqlContainer postgres = new PostgreSqlBuilder()
        .WithImage("postgres:14.18")
        .Build();
    private readonly IContainer liveKit = new ContainerBuilder()
        .WithImage("livekit/livekit-server:latest")
        .WithPortBinding(7880, assignRandomHostPort: true)
        .WithEnvironment("LIVEKIT_KEYS", $"{LiveKitApiKey}: {LiveKitApiSecret}")
        .Build();
    public string ConnectionString => postgres.GetConnectionString();
    public string LiveKitHost => liveKit.Hostname;
    public ushort LiveKitMappedPort => liveKit.GetMappedPublicPort(7880);
    
    public string LiveKitHttpBase => $"http://{LiveKitHost}:{LiveKitMappedPort}";

    public string LiveKitPublicWsUrl => $"ws://{LiveKitHost}:{LiveKitMappedPort}";
    
    public async ValueTask InitializeAsync()
    {
        await postgres.StartAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;
        await using var db = new AppDbContext(options);
        await db.Database.MigrateAsync();
        await liveKit.StartAsync();
        await WaitUntilPortAcceptsConnectionsAsync(LiveKitHost, LiveKitMappedPort, TimeSpan.FromSeconds(60));
    }
    
    public async ValueTask DisposeAsync()
    {
        await liveKit.DisposeAsync();
        await postgres.DisposeAsync();
    }
    
    private static async Task WaitUntilPortAcceptsConnectionsAsync(string host, int port, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(host, port);
                return;
            }
            catch
            {
                await Task.Delay(200);
            }
        }
        throw new TimeoutException($"LiveKit did not accept TCP on {host}:{port} within {timeout}.");
    }
}
