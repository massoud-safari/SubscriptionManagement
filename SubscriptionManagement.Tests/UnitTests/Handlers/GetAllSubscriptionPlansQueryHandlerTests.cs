using Moq;
using SubscriptionManagement.Application.SubscriptionPlans.Queries.GetAll;
using SubscriptionManagement.Domain.Contracts.Repositories;
using SubscriptionManagement.Domain.Entities;
using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Tests.UnitTests.Handlers;

public class GetAllSubscriptionPlansQueryHandlerTests
{
    private readonly Mock<ISubscriptionPlanRepository> _mockRepository;
    private readonly GetAllSubscriptionPlansQueryHandler _handler;

    public GetAllSubscriptionPlansQueryHandlerTests()
    {
        _mockRepository = new Mock<ISubscriptionPlanRepository>();
        _handler = new GetAllSubscriptionPlansQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Get_ReturnsSubscriptionPlanDtos()
    {
        // Arrange
        var plans = new List<SubscriptionPlan>
        {
            new() { Id = Guid.NewGuid(), Name = "Basic", DurationType = SubscriptionDurationType.Months, Duration = 1 },
            new() { Id = Guid.NewGuid(), Name = "Premium", DurationType = SubscriptionDurationType.Years, Duration = 1 }
        };
        _mockRepository.Setup(x => x.GetAll(It.IsAny<CancellationToken>())).ReturnsAsync(plans);

        // Act
        var result = await _handler.Get(CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Basic", result[0].Name);
        Assert.Equal("Premium", result[1].Name);
    }
}