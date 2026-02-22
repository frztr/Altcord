using Domain;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Moq;

public class ChannelTests
{
    [Fact]
    public void ChannelCreateFailEmptyName()
    {
        Result<TextChannel> result = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "",
            new ServerId(Guid.NewGuid())
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Имя канала не может быть пустым.", result.Error);
    }

    [Fact]
    public void ChannelChangeNameFailEmptyName()
    {
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            new ServerId(Guid.NewGuid())
        ).Value;
        Result result = channel.SetName("");
        Assert.True(result.IsFailure);
        Assert.Equal("Имя канала не может быть пустым.", result.Error);
    }

    [Fact]
    public void ChannelChangeNameSuccess()
    {
        String newChannelName = "newChannelName";
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            new ServerId(Guid.NewGuid())
        ).Value;
        Result result = channel.SetName(newChannelName);
        Assert.True(result.IsSuccess);
        Assert.Equal(channel.Name, newChannelName);
    }

    [Fact]
    public void ChannelCreateFailEmptyId()
    {
        Result<TextChannel> result = TextChannel.Create(
            null,
            "TextChannel",
            new ServerId(Guid.NewGuid())
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор канала не может быть пустым.", result.Error);
    }

    [Fact]
    public void ChannelCreateFailEmptyServerId()
    {
        Result<TextChannel> result = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            null
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор сервера не может быть пустым.", result.Error);
    }

    [Fact]
    public void ChannelAddMemberFailNotPrivateChannel()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            new ServerId(Guid.NewGuid())
        ).Value;
        Result result = channel.AddMember(user);
        Assert.True(result.IsFailure);
        Assert.Equal("Редактирование пользователей доступно лишь в частном канале.", result.Error);
    }

    [Fact]
    public void ChannelAddMemberFailAlreadyExists()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            new ServerId(Guid.NewGuid()),
            isPrivate: true,
            allowedUsers: new List<UserId>()
            {
                user.Id
            }
        ).Value;
        Result result = channel.AddMember(user);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь уже находится в данном канале.", result.Error);
    }

    [Fact]
    public void ChannelAddMemberSuccess()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            new ServerId(Guid.NewGuid()),
            isPrivate: true
        ).Value;
        Result result = channel.AddMember(user);
        Assert.True(result.IsSuccess);
        Assert.Contains(user.Id, channel.AllowedUsers);
    }

    [Fact]
    public void ChannelRemoveMemberFailUserNotExists()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            new ServerId(Guid.NewGuid()),
            true,
            allowedUsers: new List<UserId>() { }
        ).Value;
        Result result = channel.RemoveMember(user);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователя нет в данном канале.", result.Error);
    }
    
    [Fact]
    public void ChannelRemoveMemberFailChannelIsNotPrivate()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            new ServerId(Guid.NewGuid()),
            false,
            allowedUsers: new List<UserId>()
            {
                user.Id
            }
        ).Value;
        Result result = channel.RemoveMember(user);
        Assert.True(result.IsFailure);
        Assert.Equal("Редактирование пользователей доступно лишь в частном канале.", result.Error);
    }

    [Fact]
    public void ChannelRemoveMemberSuccess()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            new ServerId(Guid.NewGuid()),
            isPrivate: true,
            allowedUsers: new List<UserId>()
            {
                user.Id
            }
        ).Value;
        Result result = channel.RemoveMember(user);
        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(user.Id, channel.AllowedUsers);
    }

    [Fact]
    public void ChannelCreateSuccess()
    {
        var textChannelId = new TextChannelId(Guid.NewGuid());
        var serverId = new ServerId(Guid.NewGuid());
        Result<TextChannel> result = TextChannel.Create(
            textChannelId,
            "textChannelName",
            serverId
        );
        Assert.True(result.IsSuccess);
        TextChannel textChannel = result.Value;
        Assert.Equal(textChannelId, textChannel.Id);
        Assert.Equal("textChannelName", textChannel.Name);
        Assert.Equal(serverId, textChannel.ServerId);
    }
}