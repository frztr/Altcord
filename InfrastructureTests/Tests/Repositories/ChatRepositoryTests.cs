using Domain.Aggregates.Chat;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using Testing.Fixtures;
using Channel = Domain.Entities.Channel.Channel;

namespace InfrastructureTests.Tests.Repositories;

public sealed class ChatRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private ITextChannelRepository TextChannelRepository => Get<ITextChannelRepository>();
    private IVoiceChannelRepository VoiceChannelRepository => Get<IVoiceChannelRepository>();
    private IRoomRepository RoomRepository => Get<IRoomRepository>();
    private IChatRepository ChatRepository => Get<IChatRepository>();

    [Fact]
    public void AddAndFindByIdDelegatesToTextChannelRepo()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannelId id = TextChannelRepository.GetNextId();
        TextChannel channel = TextChannel.Create(id, "x", server.Id).Value;
        ChatRepository.Add(channel);
        IChat? loaded = ChatRepository.FindById(id);
        Assert.NotNull(loaded);
        Assert.Equal("x", ((TextChannel)loaded!).Name);
    }

    [Fact]
    public void GetNextIdThrowsNotSupportedException() =>
        Assert.Throws<NotSupportedException>(() => ChatRepository.GetNextId());

    [Fact]
    public void GetByIdUnknownThrowsEntityNotFoundException()
    {
        EntityNotFoundException ex = Assert.Throws<EntityNotFoundException>(() =>
            ChatRepository.GetById(new TextChannelId(Guid.NewGuid())));
        Assert.Equal(typeof(IChat), ex.EntityType);
    }

    [Fact]
    public void FindByIdUnknownReturnsNull() =>
        Assert.Null(ChatRepository.FindById(new TextChannelId(Guid.NewGuid())));

    [Fact]
    public void GetAllByIdReturnsChats()
    {
        User owner = SeedUser();
        User user2 = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannelId id1 = TextChannelRepository.GetNextId();
        VoiceChannelId id2 = VoiceChannelRepository.GetNextId();
        DialogueId id3 = RoomRepository.GetNextDialogueId();
        ChatRepository.Add(TextChannel.Create(id1, "a", server.Id).Value);
        ChatRepository.Add(VoiceChannel.Create(id2, "b", server.Id).Value);
        ChatRepository.Add(Dialogue.Create(id3, owner.Id, user2.Id, null).Value);

        IEnumerable<IChat> chats = ChatRepository.GetAllById([id1, id2, id3]).ToList();

        List<String> names = chats.OfType<Channel>().Select(x => x.Name)
            .OrderBy(x => x).ToList();
        Dialogue dialogue = chats.OfType<Dialogue>().First();
        Assert.Equal(["a", "b"], names);
        Assert.Equal([owner.Id, user2.Id], dialogue.Users);
    }

    [Fact]
    public void SaveDelegatesToTextChannelRepo()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannelId id = TextChannelRepository.GetNextId();
        TextChannel ch = TextChannel.Create(id, "old", server.Id).Value;
        ChatRepository.Add(ch);
        Assert.True(ch.SetName("new").IsSuccess);
        ChatRepository.Save(ch);
        Assert.Equal("new", ((TextChannel)ChatRepository.GetById(id)!).Name);
    }

    [Fact]
    public void SaveDelegatesToVoiceChannelRepo()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        VoiceChannelId id = VoiceChannelRepository.GetNextId();
        VoiceChannel ch = VoiceChannel.Create(id, "old", server.Id).Value;
        ChatRepository.Add(ch);
        Assert.True(ch.SetName("new").IsSuccess);
        ChatRepository.Save(ch);
        Assert.Equal("new", ((VoiceChannel)ChatRepository.GetById(id)!).Name);
    }

    [Fact]
    public void DeleteDelegatesToTextChannelRepo()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannelId id = TextChannelRepository.GetNextId();
        TextChannel ch = TextChannel.Create(id, "x", server.Id).Value;
        ChatRepository.Add(ch);
        Assert.NotNull(ChatRepository.FindById(id));
        ChatRepository.Delete(ch);
        Assert.Null(ChatRepository.FindById(id));
    }

    [Fact]
    public void DeleteDelegatesToVoiceChannelRepo()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        VoiceChannelId id = VoiceChannelRepository.GetNextId();
        VoiceChannel ch = VoiceChannel.Create(id, "x", server.Id).Value;
        ChatRepository.Add(ch);
        Assert.NotNull(ChatRepository.FindById(id));
        ChatRepository.Delete(ch);
        Assert.Null(ChatRepository.FindById(id));
    }

    [Fact]
    public void DeleteDelegatesToCallRepo()
    {
        User user1 = SeedUser();
        User user2 = SeedUser();
        DialogueId id = RoomRepository.GetNextDialogueId();
        Dialogue dialogue = Dialogue.Create(id, user1.Id, user2.Id, null).Value;
        ChatRepository.Add(dialogue);
        Assert.NotNull(ChatRepository.FindById(id));
        ChatRepository.Delete(dialogue);
        Assert.Null(ChatRepository.FindById(id));
    }
}