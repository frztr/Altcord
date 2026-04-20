using Domain.Aggregates.Message;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Testing.Fixtures;

namespace InfrastructureTests.Tests.Repositories;

public sealed class MessageRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private ITextChannelRepository TextChannelRepository => Get<ITextChannelRepository>();
    private IMessageRepository MessageRepository => Get<IMessageRepository>();

    [Fact]
    public void AddThenFindByIdRoundTripsText()
    {
        User author = SeedUser();
        Server server = SeedServer(author.Id);
        TextChannelId channelId = TextChannelRepository.GetNextId();
        TextChannel channel = TextChannel.Create(channelId, "ch", server.Id).Value;
        TextChannelRepository.Add(channel);
        MessageId msgId = MessageRepository.GetNextId();
        Message message = TextMessage.Create(msgId, channelId, author.Id, "hello", DateTime.UtcNow).Value;
        MessageRepository.Add(message);
        TextMessage? loaded = MessageRepository.FindById(msgId) as TextMessage;
        Assert.NotNull(loaded);
        Assert.Equal("hello", loaded!.Text);
    }

    [Fact]
    public void GetNextIdReturnsDistinctValues() =>
        Assert.NotEqual(MessageRepository.GetNextId().Value, MessageRepository.GetNextId().Value);

    [Fact]
    public void FindByIdUnknownReturnsNull() =>
        Assert.Null(MessageRepository.FindById(new MessageId(Guid.NewGuid())));

    [Fact]
    public void GetByIdUnknownThrows()
    {
        EntityNotFoundException ex =
            Assert.Throws<EntityNotFoundException>(() => MessageRepository.GetById(new MessageId(Guid.NewGuid())));
        Assert.Equal(typeof(Message), ex.EntityType);
    }

    [Fact]
    public void GetAllByIdReturnsMessages()
    {
        User author = SeedUser();
        Server server = SeedServer(author.Id);
        TextChannelId channelId = TextChannelRepository.GetNextId();
        TextChannelRepository.Add(TextChannel.Create(channelId, "ch", server.Id).Value);
        TextMessage m1 = TextMessage.Create(MessageRepository.GetNextId(), channelId, author.Id, "a", DateTime.UtcNow)
            .Value;
        TextMessage m2 = TextMessage.Create(MessageRepository.GetNextId(), channelId, author.Id, "b", DateTime.UtcNow)
            .Value;
        MessageRepository.Add(m1);
        MessageRepository.Add(m2);
        List<string> texts = MessageRepository.GetAllById(new[] { m1.Id, m2.Id }).OfType<TextMessage>()
            .Select(x => x.Text)
            .OrderBy(x => x).ToList();
        Assert.Equal(["a", "b"], texts);
    }

    [Fact]
    public void SaveUpdatesText()
    {
        User author = SeedUser();
        Server server = SeedServer(author.Id);
        TextChannelId channelId = TextChannelRepository.GetNextId();
        TextChannelRepository.Add(TextChannel.Create(channelId, "ch", server.Id).Value);
        TextMessage msg = TextMessage
            .Create(MessageRepository.GetNextId(), channelId, author.Id, "old", DateTime.UtcNow).Value;
        MessageRepository.Add(msg);
        Assert.True(msg.SetText("new").IsSuccess);
        MessageRepository.Save(msg);
        Assert.Equal("new", ((TextMessage)MessageRepository.GetById(msg.Id)!).Text);
    }

    [Fact]
    public void SaveUnknownThrows()
    {
        User author = SeedUser();
        Server server = SeedServer(author.Id);
        TextChannelId channelId = TextChannelRepository.GetNextId();
        TextChannelRepository.Add(TextChannel.Create(channelId, "ch", server.Id).Value);
        Assert.Throws<EntityNotFoundException>(() =>
            MessageRepository.Save(TextMessage
                .Create(new MessageId(Guid.NewGuid()), channelId, author.Id, "x", DateTime.UtcNow).Value));
    }

    [Fact]
    public void DeleteRemovesMessage()
    {
        User author = SeedUser();
        Server server = SeedServer(author.Id);
        TextChannelId channelId = TextChannelRepository.GetNextId();
        TextChannelRepository.Add(TextChannel.Create(channelId, "ch", server.Id).Value);
        TextMessage msg = TextMessage.Create(MessageRepository.GetNextId(), channelId, author.Id, "d", DateTime.UtcNow)
            .Value;
        MessageRepository.Add(msg);
        Assert.NotNull(MessageRepository.FindById(msg.Id));
        MessageRepository.Delete(msg);
        Assert.Null(MessageRepository.FindById(msg.Id));
    }

    [Fact]
    public void DeleteMissingIsNoop()
    {
        User author = SeedUser();
        Server server = SeedServer(author.Id);
        TextChannelId channelId = TextChannelRepository.GetNextId();
        TextChannelRepository.Add(TextChannel.Create(channelId, "ch", server.Id).Value);
        MessageRepository.Delete(TextMessage
            .Create(new MessageId(Guid.NewGuid()), channelId, author.Id, "x", DateTime.UtcNow).Value);
    }
}