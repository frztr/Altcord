using Domain.Specifications;
using Domain.Utils;

public class SpecificationTests
{
    [Fact]
    public void SpecificationCombo()
    {
        string value = "";

        Result result = new NotNullOrWhiteSpaceSpecification("value").Validate(value);
        Assert.True(result.IsFailure);
        Assert.Equal("Value не может быть пустым.", result.Error);
    }
}