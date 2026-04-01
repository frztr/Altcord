namespace ApplicationLayer.Auth.Abstractions;

public interface IUserCredentialsRepository
{
    bool ExistsByLogin(string login);
    UserCredentials? FindByLogin(string login);
    void Add(UserCredentials credentials);
    void Save(UserCredentials credentials);
}