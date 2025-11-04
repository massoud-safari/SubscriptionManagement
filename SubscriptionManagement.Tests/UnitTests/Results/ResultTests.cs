using SubscriptionManagement.Domain.Contracts.Results;

namespace SubscriptionManagement.Tests.UnitTests.Results;

public class ResultTests
{
    [Fact]
    public void Success_ReturnsSuccessResult()
    {
        // Act
        var result = Result.Success("Operation completed");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Operation completed", result.Message);
    }

    [Fact]
    public void Failure_ReturnsFailureResult()
    {
        // Act
        var result = Result.Failure("Operation failed");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Operation failed", result.Message);
    }
}