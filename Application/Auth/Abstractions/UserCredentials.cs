using Domain.Aggregates.User;

namespace ApplicationLayer.Auth.Abstractions;

public sealed record UserCredentials(
    UserId UserId,
    string Login,
    string PasswordHash
);