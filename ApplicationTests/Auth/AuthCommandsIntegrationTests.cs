using ApplicationLayer.Auth.Abstractions;
using ApplicationLayer.Auth.Login;
using ApplicationLayer.Auth.Signup;
using Testing.Fixtures;

namespace ApplicationTests.Auth;

public sealed class AuthCommandsIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private IUserCredentialsRepository CredentialsRepository => GetService<IUserCredentialsRepository>();

    [Fact]
    public async Task SignupCreatesUserCredentialsAndReturnsTokens()
    {
        SignupCommand command = new SignupCommand("alice", "Secret123!");
        Domain.Utils.Result<AuthTokensDto> result = await Mediator.Send(command, TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        UserCredentials? credentials = CredentialsRepository.FindByLogin("alice");
        Assert.NotNull(credentials);
        Assert.Equal("alice", credentials!.Login);
    }

    [Fact]
    public async Task LoginReturnsFailureForUnknownLogin()
    {
        LoginCommand command = new LoginCommand("unknown", "Secret123!");
        Domain.Utils.Result<AuthTokensDto> result = await Mediator.Send(command, TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task LoginReturnsTokensForValidCredentials()
    {
        SignupCommand signupCommand = new SignupCommand("bob", "Secret123!");
        Domain.Utils.Result<AuthTokensDto> signupResult = await Mediator.Send(signupCommand, TestContext.Current.CancellationToken);
        Assert.True(signupResult.IsSuccess);
        LoginCommand loginCommand = new LoginCommand("bob", "Secret123!");
        Domain.Utils.Result<AuthTokensDto> loginResult = await Mediator.Send(loginCommand, TestContext.Current.CancellationToken);
        Assert.True(loginResult.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(loginResult.Value.AccessToken));
    }
}