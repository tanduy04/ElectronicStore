using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.UnitTests.Common;

public class ResultTests
{
    private static readonly Error NotFound = Error.NotFound("Brand.NotFound", "Brand not found");

    [Fact]
    public void Success_carries_the_value()
    {
        Result<int> result = 42;

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
        Assert.Equal(Error.None, result.Error);
    }

    [Fact]
    public void Failure_carries_the_error_and_has_no_value()
    {
        Result<int> result = NotFound;

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }

    [Fact]
    public void Failure_without_an_error_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => Result.Failure(Error.None));
    }
}
