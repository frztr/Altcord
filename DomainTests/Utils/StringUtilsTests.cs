using Domain.Utils;

public class StringUtilsTests
{
    [Fact]
    public void UpperCaseTest()
    {
        string str = "example";
        Assert.Equal("Example", str.BeginWithUpperCase());
    }

    [Fact]
    public void LowerCaseTest()
    {
        string str = "Example";
        Assert.Equal("example", str.BeginWithLowerCase());
    }
}