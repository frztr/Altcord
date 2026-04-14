using ApplicationLayer.Chat.Services;
using ApplicationLayer.DTO;
using ApplicationLayer.Users.GetInfo;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Repositories;
using Moq;

namespace ApplicationTests.Chat.Services;

public sealed class ChatTargetResolverTests
{
    [Fact]
    public async Task ResolveReturnsExistingChatWhenFoundByChatId()
    {
        User actor = User.Create(new UserId(Guid.NewGuid()), "actor").Value;
        TextChannel chat = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "general",
            new Domain.Aggregates.Server.ServerId(Guid.NewGuid())
        ).Value;
        Mock<IChatRepository> chatRepo = new();
        chatRepo.Setup(x => x.FindById(It.Is<IChatId>(id => id.Value == chat.Id.Value)))
            .Returns(chat);
        ChatTargetResolver resolver = CreateResolver(
            chatRepo: chatRepo.Object);
        var result =
            await resolver.Resolve(actor, chat.Id.Value, createDialogueIfMissing: true, CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Same(chat, result.Value);
    }

    [Fact]
    public async Task ResolveReturnsExistingDialogueByOtherUserIdWhenDialogueExists()
    {
        User actor = User.Create(new UserId(Guid.NewGuid()), "actor").Value;
        User other = User.Create(new UserId(Guid.NewGuid()), "other").Value;
        Dialogue dialogue = Dialogue.Create(
            new DialogueId(Guid.NewGuid()),
            actor.Id,
            other.Id,
            null
        ).Value;
        Mock<IChatRepository> chatRepo = new();
        chatRepo.Setup(x => x.FindById(It.Is<IChatId>(id => id.Value == other.Id.Value)))
            .Returns((IChat?)null);
        chatRepo.Setup(x => x.FindById(It.Is<IChatId>(id => id.Value == dialogue.Id.Value)))
            .Returns(dialogue);
        Mock<IUserRepository> userRepo = new();
        userRepo.Setup(x => x.FindById(other.Id)).Returns(other);
        Mock<IUserChatReadService> userChatRead = new();
        userChatRead.Setup(x => x.GetChatsByUser(actor.Id))
            .ReturnsAsync(new List<SimpleChatDto>
            {
                new(dialogue.Id.Value, "dialogue", new List<SimpleUserDto>
                {
                    new(actor.Id.Value, actor.Name),
                    new(other.Id.Value, other.Name)
                })
            });
        ChatTargetResolver resolver = CreateResolver(
            chatRepo: chatRepo.Object,
            userRepo: userRepo.Object,
            userChatRead: userChatRead.Object);
        var result =
            await resolver.Resolve(actor, other.Id.Value, createDialogueIfMissing: true, CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Same(dialogue, result.Value);
    }

    [Fact]
    public async Task ResolveCreatesDialogueWhenMissingAndCreateAllowed()
    {
        User actor = User.Create(new UserId(Guid.NewGuid()), "actor").Value;
        User other = User.Create(new UserId(Guid.NewGuid()), "other").Value;
        Mock<IChatRepository> chatRepo = new();
        chatRepo.Setup(x => x.FindById(It.IsAny<IChatId>())).Returns((IChat?)null);
        IChat? addedChat = null;
        chatRepo.Setup(x => x.Add(It.IsAny<IChat>()))
            .Callback<IChat>(c => addedChat = c);
        Mock<IUserRepository> userRepo = new();
        userRepo.Setup(x => x.FindById(other.Id)).Returns(other);
        Mock<IUserChatReadService> userChatRead = new();
        userChatRead.Setup(x => x.GetChatsByUser(actor.Id))
            .ReturnsAsync(new List<SimpleChatDto>());
        Mock<IRoomRepository> roomRepo = new();
        roomRepo.Setup(x => x.GetNextDialogueId())
            .Returns(new DialogueId(Guid.NewGuid()));
        ChatTargetResolver resolver = CreateResolver(
            chatRepo: chatRepo.Object,
            userRepo: userRepo.Object,
            userChatRead: userChatRead.Object,
            roomRepo: roomRepo.Object);
        var result =
            await resolver.Resolve(actor, other.Id.Value, createDialogueIfMissing: true, CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.NotNull(addedChat);
        Assert.IsType<Dialogue>(result.Value);
        Dialogue created = (Dialogue)result.Value;
        Assert.Contains(actor.Id, created.Users);
        Assert.Contains(other.Id, created.Users);
    }

    [Fact]
    public async Task ResolveReturnsFailureWhenDialogueMissingAndCreateDisabled()
    {
        User actor = User.Create(new UserId(Guid.NewGuid()), "actor").Value;
        User other = User.Create(new UserId(Guid.NewGuid()), "other").Value;
        Mock<IChatRepository> chatRepo = new();
        chatRepo.Setup(x => x.FindById(It.IsAny<IChatId>())).Returns((IChat?)null);
        Mock<IUserRepository> userRepo = new();
        userRepo.Setup(x => x.FindById(other.Id)).Returns(other);
        Mock<IUserChatReadService> userChatRead = new();
        userChatRead.Setup(x => x.GetChatsByUser(actor.Id))
            .ReturnsAsync(new List<SimpleChatDto>());
        ChatTargetResolver resolver = CreateResolver(
            chatRepo: chatRepo.Object,
            userRepo: userRepo.Object,
            userChatRead: userChatRead.Object);
        var result =
            await resolver.Resolve(actor, other.Id.Value, createDialogueIfMissing: false, CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Чат не найден.", result.Error);
    }

    [Fact]
    public async Task ResolveReturnsFailureWhenTargetIsCurrentUser()
    {
        User actor = User.Create(new UserId(Guid.NewGuid()), "actor").Value;
        Mock<IChatRepository> chatRepo = new();
        chatRepo.Setup(x => x.FindById(It.IsAny<IChatId>())).Returns((IChat?)null);
        ChatTargetResolver resolver = CreateResolver(chatRepo: chatRepo.Object);
        var result =
            await resolver.Resolve(actor, actor.Id.Value, createDialogueIfMissing: true, CancellationToken.None);
        Assert.True(result.IsFailure);
        Assert.Equal("Нельзя создать диалог с самим собой.", result.Error);
    }

    private static ChatTargetResolver CreateResolver(
        IChatRepository? chatRepo = null,
        IUserRepository? userRepo = null,
        IUserChatReadService? userChatRead = null,
        IRoomRepository? roomRepo = null)
    {
        chatRepo ??= Mock.Of<IChatRepository>();
        userRepo ??= Mock.Of<IUserRepository>();
        userChatRead ??= Mock.Of<IUserChatReadService>();
        roomRepo ??= Mock.Of<IRoomRepository>();
        return new ChatTargetResolver(chatRepo, userRepo, userChatRead, roomRepo);
    }
}