using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public sealed class UserCredentialsEntity
{
    public UserId UserId { get; set; } = null!;
    public string Login { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public UserEntity User { get; set; } = null!;
}