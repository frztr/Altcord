using Domain;
using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Aggregates.VoiceChannelAggregate;
using Domain.Aggregates.VoiceChatAggregate;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Domain.Services.Voice;

public class VoiceChannelUserConnectedTests
{
    public VoiceChannelUserConnectedTests() {
        DomainEventPublisher.Init(
            new ServiceCollection().BuildServiceProvider()
        );
    }

    [Fact]
    public void Test1()
    {
        VoiceChannel voiceChannel = new VoiceChannel(
            new VoiceChannelId(Guid.NewGuid()),
            "vch",
            new ChatId(Guid.NewGuid()),
            new VoiceChatId(Guid.NewGuid()),
            new ServerId(Guid.NewGuid())
        );

        Client client = new Client(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            new VoiceChatId(Guid.NewGuid())
        );

        voiceChannel.isPrivate = true;
        voiceChannel.AllowedUsers = new List<UserId>();

        var ex = Assert.Throws<Exception>(() => voiceChannel.Connect(client));
        Assert.Equal("Данный пользователь не может подключиться к этому каналу.", ex.Message);             
    }

}