using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Persistence;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        string currentDirectory = Directory.GetCurrentDirectory();
        string[] candidates =
        [
            Path.Combine(currentDirectory, "appsettings.json"),
            Path.Combine(currentDirectory, "appsettings.Development.json"),
            Path.Combine(currentDirectory, "WebApp", "appsettings.json"),
            Path.Combine(currentDirectory, "WebApp", "appsettings.Development.json"),
            Path.Combine(currentDirectory, "..", "WebApp", "appsettings.json"),
            Path.Combine(currentDirectory, "..", "WebApp", "appsettings.Development.json")
        ];
        IConfigurationBuilder builder = new ConfigurationBuilder()
            .AddEnvironmentVariables();
        foreach (string path in candidates)
        {
            if (File.Exists(path))
            {
                builder.AddJsonFile(path, optional: false);
            }
        }
        IConfigurationRoot configuration = builder.Build();
        string? connectionString =
            configuration.GetConnectionString("DefaultConnection") ??
            configuration["ConnectionStrings:DefaultConnection"] ??
            "Host=localhost;Port=5442;Database=altcord;Username=postgres;Password=postgres";
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        DbContextOptionsBuilder<AppDbContext> optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        return new AppDbContext(optionsBuilder.Options);
    }
}