using Domain;
using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Aggregates.VoiceChatAggregate;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Domain.Services.Voice;

public class VoiceDisconnectTests
{
    public VoiceDisconnectTests()
    {
        DomainEventPublisher.Init(new ServiceCollection().BuildServiceProvider());
    }

    [Fact]
    public void Test1()
    {
        VoiceChat chat = new VoiceChat(
            new VoiceChatId(Guid.NewGuid())
        );
        Client client = new Client(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            null);
        chat.Connect(client);
        chat.Disconnect(client);
        Assert.DoesNotContain(client.Id, chat.Members.Select(x=>x.ClientId));
    }
}