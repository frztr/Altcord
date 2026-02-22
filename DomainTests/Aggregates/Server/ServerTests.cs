using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Utils;

public class ServerTests
{
    [Fact]
    public void ServerCreateFailEmptyId()
    {
        Result<Server> result = Server.Create(
            null,
            null,
            null
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор сервера не может быть пустым.", result.Error);
    }

    [Fact]
    public void ServerCreateFailEmptyOwnerId()
    {
        Result<Server> result = Server.Create(
            new ServerId(Guid.NewGuid()),
            null,
            null
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор владельца не может быть пустым.", result.Error);
    }

    [Fact]
    public void ServerCreateFailEmptyName()
    {
        Result<Server> result = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            null
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Название сервера не может быть пустым.", result.Error);
    }

    [Fact]
    public void ServerСhangeNameFailEmptyValue()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        Result result = server.SetName("");

        Assert.True(result.IsFailure);
        Assert.Equal("Название сервера не может быть пустым.", result.Error);
    }
    
    [Fact]
    public void ServerСhangeNameSuccess()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        Result result = server.SetName("serverName2");

        Assert.True(result.IsSuccess);
        Assert.Equal("serverName2", server.Name);
    }

    [Fact]
    public void ServerCreateSuccess()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        UserId userId = new UserId(Guid.NewGuid());
        Server server = Server.Create(
            serverId,
            userId,
            "serverName"
        ).Value;
        Assert.Equal(serverId, server.Id);
        Assert.Equal(userId, server.Owner);
        Assert.Equal("serverName", server.Name);
        Assert.NotNull(server.TextChannels);
        Assert.NotNull(server.VoiceChannels);
    }

    [Fact]
    public void ServerCreateWithChannelsSuccess()
    {
        var serverId = new ServerId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());
        var server = Server.Create(
            serverId,
            userId,
            "serverName",
            new List<TextChannelId>()
            {
                new TextChannelId(Guid.NewGuid())
            },
            new List<VoiceChannelId>()
            {
                new VoiceChannelId(Guid.NewGuid())
            }
        ).Value;
        Assert.Equal(serverId, server.Id);
        Assert.Equal(userId, server.Owner);
        Assert.Equal("serverName", server.Name);
        Assert.NotNull(server.TextChannels);
        Assert.NotNull(server.VoiceChannels);
    }

    [Fact]
    public void ServerAddTextChannelFailTooMany()
    {
        var server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName",
            Enumerable
                .Repeat(new TextChannelId(Guid.NewGuid()), 200)
                .ToList(),
            Enumerable
                .Repeat(new VoiceChannelId(Guid.NewGuid()), 200)
                .ToList()
        ).Value;
        Result result = server.CreateTextChannel(
            new TextChannelId(Guid.NewGuid()),
            "textChannelName"
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Сервер не может иметь более 200 текстовых каналов.", result.Error);
    }
    
    [Fact]
    public void ServerAddTextChannelFailBadName()
    {
        var server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName",
            null,
            null
        ).Value;
        Result result = server.CreateTextChannel(
            new TextChannelId(Guid.NewGuid()),
            ""
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Имя канала не может быть пустым.", result.Error);
    }

    [Fact]
    public void ServerAddVoiceChannelFailTooMany()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName",
            Enumerable
                .Repeat(new TextChannelId(Guid.NewGuid()), 200)
                .ToList(),
            Enumerable
                .Repeat(new VoiceChannelId(Guid.NewGuid()), 200)
                .ToList()
        ).Value;
        Result result = server.CreateVoiceChannel(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelName"
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Сервер не может иметь более 200 голосовых каналов.", result.Error);
    }

    [Fact]
    public void ServerDeleteTextChannelFailNoChannelFound()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        TextChannel textChannel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "textChannelName",
            new ServerId(Guid.NewGuid())
        ).Value;

        Result result = server.DeleteTextChannel(textChannel);
        Assert.True(result.IsFailure);
        Assert.Equal("На сервере нет этого канала.", result.Error);
    }

    [Fact]
    public void ServerDeleteVoiceChannelFailNoChannelFound()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        VoiceChannel voiceChannel = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelName",
            new ServerId(Guid.NewGuid())
        ).Value;

        Result result = server.DeleteVoiceChannel(voiceChannel);
        Assert.True(result.IsFailure);
        Assert.Equal("На сервере нет этого канала.", result.Error);
    }

    [Fact]
    public void ServerAddAndRemoveTextChannelSuccess()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        TextChannel textChannel = server.CreateTextChannel(
            new TextChannelId(Guid.NewGuid()),
            "textChannelName"
        ).Value;
        Assert.Contains(textChannel.Id, server.TextChannels);
        server.DeleteTextChannel(textChannel);
        Assert.DoesNotContain(textChannel.Id, server.TextChannels);
    }

    [Fact]
    public void ServerAddAndRemoveVoiceChannelSuccess()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        VoiceChannel voiceChannel = server.CreateVoiceChannel(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelName"
        ).Value;
        Assert.Contains(voiceChannel.Id, server.VoiceChannels);
        server.DeleteVoiceChannel(voiceChannel);
        Assert.DoesNotContain(voiceChannel.Id, server.VoiceChannels);
    }
}