using Domain.Aggregates;

namespace DomainTests;

public class UserTests
{
    [Fact]
    public void Test1()
    {
        User user = new User();
        Assert.NotNull(user.userId);
    }
}
