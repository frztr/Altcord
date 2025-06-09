using Domain;
using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.MessageAggregate;
using Domain.Aggregates.UserAggregate;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Domain.Services.Chatting;

public class MessageDeletedTests
{
    public MessageDeletedTests()
    {
        var provider = new ServiceCollection()
        .BuildServiceProvider();
        DomainEventPublisher.Init(provider);
    }

    [Fact]
    public void Test1()
    {
        Message message = new Message(
            new ChatId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            ""
        );
        message.markAsDeleted();
        Assert.Equal(true, message.IsDeleted);
    }

    [Fact]
    public void Test2()
    {
        Message message = new Message(
            new ChatId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            ""
        );
        message.markAsDeleted();

        var ex = Assert.Throws<Exception>(() => message.markAsDeleted());
        Assert.Equal("Сообщение уже удалено.", ex.Message);
    }
}