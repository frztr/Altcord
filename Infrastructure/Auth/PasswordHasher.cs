using ApplicationLayer.Auth.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Auth;

public sealed class PasswordHasher : IPasswordHasher
{
    private sealed class PasswordHasherUser
    {
    }
    private readonly Microsoft.AspNetCore.Identity.PasswordHasher<PasswordHasherUser> hasher =
        new();
    public string Hash(string password)
    {
        PasswordHasherUser user = new PasswordHasherUser();
        return hasher.HashPassword(user, password);
    }
    public bool Verify(string password, string passwordHash)
    {
        PasswordHasherUser user = new PasswordHasherUser();
        PasswordVerificationResult result = hasher.VerifyHashedPassword(user, passwordHash, password);
        return result == PasswordVerificationResult.Success ||
               result == PasswordVerificationResult.SuccessRehashNeeded;
    }
}