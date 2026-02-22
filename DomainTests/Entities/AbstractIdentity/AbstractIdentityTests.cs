using Domain.Aggregates.Message;
using Domain.Aggregates.User;

public class AbstractIdentityTests
{
    [Fact]
    public void AbstractIdentityEqualsFalseDifferentTypes()
    {
        Assert.False(
        new MessageId(Guid.NewGuid())
        .Equals(new UserId(Guid.NewGuid()))
        );
    }

    [Fact]
    public void AbstractIdentityEqualsFalseEqualNull()
    {
        Assert.False(
            new MessageId(Guid.NewGuid())
            .Equals(null)
        );
    }

    [Fact]
    public void AbstractIdentitySuccess()
    {
        var guid = Guid.NewGuid();
        Assert.True(
            new MessageId(guid)
            .Equals(
                new MessageId(guid)
            )
        );
    }
}