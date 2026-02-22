using System.Linq.Expressions;
using System.Text.Json.Nodes;
using Domain;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Domain.Repositories;
using Domain.Services;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Domain.Services.Voice;

public class VoiceChatTests
{
    public VoiceChatTests()
    {
        DomainEventPublisher.Init(new ServiceCollection().BuildServiceProvider());
    }

    [Fact]
    public void VoiceChatCreateFail()
    {
        Result<VoiceChat> result = VoiceChat.Create(
            null
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор голосового чата не может быть пустым.", result.Error);
    }

    [Fact]
    public void VoiceChatCreateSuccess()
    {
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid())
        ).Value;
        IVoiceChat voiceChat = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelName",
            new ServerId(Guid.NewGuid()),
            activeClients: new List<Client>()
            {
                client
            }
        ).Value;
        Assert.Contains(client.Id, voiceChat.Clients.Select(x => x.ClientId));
    }

    [Fact]
    public void VoiceChatConnectFailTooManyClients()
    {
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            null).Value;

        IVoiceChat chat = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelId",
            new ServerId(Guid.NewGuid()),
            activeClients: Enumerable.Repeat(
                Client.Create(
                    new ClientId(Guid.NewGuid()),
                    new UserId(Guid.NewGuid())
                ).Value,
                100).ToList()
        ).Value;
        Result result = chat.Connect(client);
        Assert.True(result.IsFailure);
        Assert.Equal("Клиентов голосового чата не может быть более 100.", result.Error);
    }

    [Fact]
    public void VoiceChatConnectFailClientNull()
    {
        IVoiceChat chat = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelId",
            new ServerId(Guid.NewGuid()),
            false
        ).Value;
        Assert.Throws<ArgumentNullException>(() => chat.Connect(null));
    }

    [Fact]
    public void VoiceChatConnectFailAlreadyConnected()
    {
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            null).Value;

        IVoiceChat chat = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelId",
            new ServerId(Guid.NewGuid()),
            activeClients: new List<Client>() { client }
        ).Value;
        Result result = chat.Connect(client);
        Assert.True(result.IsFailure);
        Assert.Equal("Клиент уже подключен к этому голосовому чату.", result.Error);
    }

    [Fact]
    public void VoiceChatDisconnectSuccess()
    {
        IVoiceChat chat = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelName",
            new ServerId(Guid.NewGuid())
        ).Value;
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            null).Value;
        chat.Connect(client);
        chat.Disconnect(client);
        Assert.DoesNotContain(client.Id, chat.Clients.Select(x => x.ClientId));
    }

    [Fact]
    public void VoiceChatDisconnectFailClientNotFound()
    {
        IVoiceChat chat = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelName",
            new ServerId(Guid.NewGuid())
        ).Value;
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            null).Value;
        Result result = chat.Disconnect(client);
        Assert.True(result.IsFailure);
        Assert.Equal("Данный клиент не подключен к этому голосовому чату.", result.Error);
    }
}