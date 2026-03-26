using Domain.Aggregates.Client;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Utils;

public class ClientTests
{
    [Fact]
    public void ClientCreateFailEmptyId()
    {
        Result<Client> result = Client.Create(
            null,
            new UserId(Guid.NewGuid()),
            new VoiceChannelId(Guid.NewGuid())
        );

        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор клиента не может быть пустым.", result.Error);
    }

    [Fact]
    public void ClientCreateFailEmptyUserId()
    {
        Result<Client> result = Client.Create(
            new ClientId(Guid.NewGuid()),
            null,
            new VoiceChannelId(Guid.NewGuid())
        );

        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор пользователя не может быть пустым.", result.Error);
    }
}