using ApplicationLayer.Auth.Abstractions;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class UserCredentialsRepository(AppDbContext db) : IUserCredentialsRepository
{
    public bool ExistsByLogin(string login) =>
        db.UserCredentials.Any(x => x.Login == login);

    public UserCredentials? FindByLogin(string login)
    {
        UserCredentialsEntity? entity = db.UserCredentials
            .AsNoTracking()
            .FirstOrDefault(x => x.Login == login);
        if (entity is null) return null;
        return new UserCredentials(
            entity.UserId,
            entity.Login,
            entity.PasswordHash
        );
    }

    public void Add(UserCredentials credentials)
    {
        var entity = new UserCredentialsEntity
        {
            UserId = credentials.UserId,
            Login = credentials.Login,
            PasswordHash = credentials.PasswordHash
        };
        db.UserCredentials.Add(entity);
        db.SaveChanges();
    }

    public void Save(UserCredentials credentials)
    {
        UserCredentialsEntity? existing = db.UserCredentials
            .FirstOrDefault(x => x.UserId.Equals(credentials.UserId));
        if (existing is null)
            throw new InvalidOperationException($"Credentials for user {credentials.UserId} not found.");
        existing.Login = credentials.Login;
        existing.PasswordHash = credentials.PasswordHash;
        db.SaveChanges();
    }
}