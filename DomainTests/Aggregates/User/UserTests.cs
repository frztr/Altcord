using Domain;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;

public class UserTests
{
    public UserTests()
    {
        DomainEventPublisher.Init(
            new ServiceCollection()
                .BuildServiceProvider()
        );
    }

    [Fact]
    public void UserCreateFailEmptyId()
    {
        Result<User> createUserResult = User.Create(
            null,
            "username"
        );
        Assert.True(createUserResult.IsFailure);
        Assert.Equal("Идентификатор пользователя не может быть пустым.", createUserResult.Error);
    }

    [Fact]
    public void UserCreateFailEmptyName()
    {
        Result<User> createUserResult = User.Create(
            new UserId(Guid.NewGuid()),
            null
        );
        Assert.True(createUserResult.IsFailure);
        Assert.Equal("Имя пользователя не может быть пустым.", createUserResult.Error);
    }

    [Fact]
    public void UserCreateFailEmptyNameString()
    {
        Result<User> createUserResult = User.Create(
            new UserId(Guid.NewGuid()),
            ""
        );
        Assert.True(createUserResult.IsFailure);
        Assert.Equal("Имя пользователя не может быть пустым.", createUserResult.Error);
    }

    [Fact]
    public void UserChangeNameFailEmptyValue()
    {
        var user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        Result result = user.SetName("");
        Assert.True(result.IsFailure);
        Assert.Equal("Имя пользователя не может быть пустым.", result.Error);
    }

    [Fact]
    public void UserChangeNameSuccess()
    {
        var user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        Result result = user.SetName("username2");
        Assert.True(result.IsSuccess);
        Assert.Equal("username2", user.Name);
    }

    [Fact]
    public void UserCreateSuccess()
    {
        var userId = new UserId(Guid.NewGuid());
        var name = "username";
        Result<User> createUserResult = User.Create(
            userId,
            name
        );
        Assert.True(createUserResult.IsSuccess);
        Assert.Equal(userId, createUserResult.Value.Id);
        Assert.Equal(name, createUserResult.Value.Name);
    }

    [Fact]
    public void UserJoinServerFailTooManyServers()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: Enumerable.Repeat(
                new ServerId(Guid.NewGuid()),
                200).ToList()
        ).Value;
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;
        Result joinResult = user.JoinServer(server);
        Assert.True(joinResult.IsFailure);
        Assert.Equal("Пользователь не может быть участником более 200 серверов.", joinResult.Error);
    }

    [Fact]
    public void UserJoinServerFailAlreadyMember()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: new List<ServerId>()
            {
                server.Id
            }
        ).Value;

        Result joinResult = user.JoinServer(server);
        Assert.True(joinResult.IsFailure);
        Assert.Equal("Пользователь уже член сервера.", joinResult.Error);
    }

    [Fact]
    public void UserJoinServerSuccess()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;

        Result result = user.JoinServer(server);
        Assert.True(result.IsSuccess);
        Assert.Contains(server.Id, user.Servers);
    }

    [Fact]
    public void UserLeaveServerFailUserNotFound()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;

        Result result = user.LeaveServer(server);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не является членом сервера.", result.Error);
    }

    [Fact]
    public void UserLeaveServerFailOwnerCantLeave()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: new List<ServerId>() { serverId }
        ).Value;

        Server server = Server.Create(
            serverId,
            user.Id,
            "serverName"
        ).Value;

        Result result = user.LeaveServer(server);
        Assert.True(result.IsFailure);
        Assert.Equal("Владелец сервера не может покинуть сервер.", result.Error);
    }

    [Fact]
    public void UserLeaveServerSuccess()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: new List<ServerId>() { serverId }
        ).Value;

        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        Result result = user.LeaveServer(server);
        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(server.Id, user.Servers);
    }

    [Fact]
    public void UserAddFriendFailAlreadyFriends()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1",
            friends: new List<UserId>() { user2Id }
        ).Value;

        User user2 = User.Create(
            user2Id,
            "username2",
            friends: new List<UserId>() { user1.Id }
        ).Value;

        Result addFriendResult = user1.AddFriend(user2);
        Assert.True(addFriendResult.IsFailure);
        Assert.Equal("Пользователи уже друзья.", addFriendResult.Error);
    }

    [Fact]
    public void UserAddFriendFailTooManyFriends()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1",
            friends: Enumerable.Repeat(
                new UserId(Guid.NewGuid()),
                1000
            ).ToList()
        ).Value;

        User user2 = User.Create(
            user2Id,
            "username2"
        ).Value;

        Result addFriendResult = user1.AddFriend(user2);

        Assert.True(addFriendResult.IsFailure);
        Assert.Equal("Друзей не может быть более 1000.", addFriendResult.Error);
    }

    [Fact]
    public void UserAddFriendSuccess()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1"
        ).Value;

        User user2 = User.Create(
            user2Id,
            "username2"
        ).Value;

        user1.AddFriend(user2);
        user2.AddFriend(user1);
        Assert.Contains(user1.Id, user2.Friends);
        Assert.Contains(user2.Id, user1.Friends);
    }

    [Fact]
    public void UserRemoveFriendFailFriendNotFound()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1"
        ).Value;

        User user2 = User.Create(
            user2Id,
            "username2"
        ).Value;

        Result result = user1.RemoveFriend(user2);
        Assert.Equal("Пользователь в списке друзей не найден.", result.Error);
    }

    [Fact]
    public void UserRemoveFriendSuccess()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1",
            friends: new List<UserId>() { user2Id }
        ).Value;

        User user2 = User.Create(
            user2Id,
            "username2",
            friends: new List<UserId>() { user1.Id }
        ).Value;

        user1.RemoveFriend(user2);
        user2.RemoveFriend(user1);
        Assert.DoesNotContain(user1.Id, user2.Friends);
        Assert.DoesNotContain(user2.Id, user1.Friends);
    }

    [Fact]
    public void UserSendReceiveRequestFailSamePerson()
    {
        var user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        Result sendResult = user1.SendRequest(user1);
        Assert.True(sendResult.IsFailure);
        Assert.Equal("Отправитель заявки и получатель не должны совпадать.", sendResult.Error);
        Result receiveResult = user1.ReceiveRequest(user1);
        Assert.True(receiveResult.IsFailure);
        Assert.Equal("Отправитель заявки и получатель не должны совпадать.", receiveResult.Error);
    }

    [Fact]
    public void UserAddFriendFailSamePerson()
    {
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        Result result = user1.AddFriend(user1);
        Assert.True(result.IsFailure);
        Assert.Equal("Отправитель заявки и получатель не должны совпадать.", result.Error);
    }

    [Fact]
    public void UserReceiveRequestFailRequestAlreadyExists()
    {
        var user2Id = new UserId(Guid.NewGuid());
        var user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1",
            incomingRequests: new List<UserId>() { user2Id }
        ).Value;
        var user2 = User.Create(
            user2Id,
            "username2",
            outcomingRequests: new List<UserId>() { user1.Id }
        ).Value;
        Result result = user1.ReceiveRequest(user2);
        Assert.True(result.IsFailure);
        Assert.Equal("Заявка от данного пользователя к текущему существует.", result.Error);
    }

    [Fact]
    public void UserReceiveRequestFailRequestTooManyIncomingRequests()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1",
            incomingRequests: Enumerable.Repeat(
                new UserId(Guid.NewGuid()),
                500
            ).ToList()
        ).Value;
        User user2 = User.Create(
            user2Id,
            "username2"
        ).Value;
        Result result = user1.ReceiveRequest(user2);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не может получать заявки.", result.Error);
    }

    [Fact]
    public void UserSendReceiveRequestSuccess()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1"
        ).Value;
        User user2 = User.Create(
            user2Id,
            "username2"
        ).Value;
        Result sendRequestResult = user2.SendRequest(user1);
        Result receiveRequestResult = user1.ReceiveRequest(user2);
        Assert.True(receiveRequestResult.IsSuccess);
        Assert.True(sendRequestResult.IsSuccess);
        Assert.Contains(user1.Id, user2.OutcomingRequests);
        Assert.Contains(user2.Id, user1.IncomingRequests);
    }

    [Fact]
    public void UserSendRequestFailAlreadySent()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1",
            outcomingRequests: new List<UserId>()
            {
                user2Id
            }
        ).Value;
        User user2 = User.Create(
            user2Id,
            "username2",
            incomingRequests: new List<UserId>()
            {
                user1.Id
            }
        ).Value;
        Result result = user1.SendRequest(user2);
        Assert.True(result.IsFailure);
        Assert.Equal("Заявка данному пользователю уже отправлена.", result.Error);
    }

    [Fact]
    public void UserSendRequestFailUserCantSendRequests()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1",
            outcomingRequests: Enumerable.Repeat(
                new UserId(Guid.NewGuid()),
                500
            ).ToList()
        ).Value;
        User user2 = User.Create(
            user2Id,
            "username2"
        ).Value;
        Result result = user1.SendRequest(user2);
        Assert.True(result.IsFailure);
        Assert.Equal("Данный пользователь не может отправлять заявки.", result.Error);
    }

    [Fact]
    public void UserDeleteIncomingRequestFailNotFound()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1"
        ).Value;
        User user2 = User.Create(
            user2Id,
            "username2"
        ).Value;
        Result result = user1.DeleteIncomingRequest(user2);
        Assert.True(result.IsFailure);
        Assert.Equal("Заявка от данного пользователя не найдена.", result.Error);
    }

    [Fact]
    public void UserDeleteOutcomingRequestFailNotFound()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1"
        ).Value;
        User user2 = User.Create(
            user2Id,
            "username2"
        ).Value;
        Result result = user1.DeleteOutcomingRequest(user2);
        Assert.True(result.IsFailure);
        Assert.Equal("Заявка к данному пользователю не найдена.", result.Error);
    }

    [Fact]
    public void UserDeleteIncomingOutcomingRequestSuccess()
    {
        UserId user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "username1",
            incomingRequests: new List<UserId>() { user2Id }
        ).Value;
        User user2 = User.Create(
            user2Id,
            "username2",
            outcomingRequests: new List<UserId>() { user1.Id }
        ).Value;
        Result deleteResult1 = user1.DeleteIncomingRequest(user2);
        Result deleteResult2 = user2.DeleteOutcomingRequest(user1);
        Assert.True(deleteResult1.IsSuccess);
        Assert.True(deleteResult2.IsSuccess);
    }
}