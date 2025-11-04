using Moq;
using SubscriptionManagement.Application.UserSubscriptions.Queries.GetAll;
using SubscriptionManagement.Domain.Contracts.Application;
using SubscriptionManagement.Domain.Contracts.Repositories;
using SubscriptionManagement.Domain.Entities;
using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Tests.UnitTests.Handlers;

public class GetAllUserSubscriptionsQueryHandlerTests
{
    private readonly Mock<IUserSubscriptionRepository> _mockRepository;
    private readonly Mock<IUserInfoProvider> _mockUserInfoProvider;
    private readonly GetAllUserSubscriptionsQueryHandler _handler;
    private readonly Guid _userId = Guid.NewGuid();

    public GetAllUserSubscriptionsQueryHandlerTests()
    {
        _mockRepository = new Mock<IUserSubscriptionRepository>();
        _mockUserInfoProvider = new Mock<IUserInfoProvider>();
        _mockUserInfoProvider.Setup(x => x.GetUserId()).Returns(_userId);
        _handler = new GetAllUserSubscriptionsQueryHandler(_mockRepository.Object, _mockUserInfoProvider.Object);
    }

    [Fact]
    public async Task GetAsync_ReturnsUserSubscriptionDtos()
    {
        // Arrange
        var subscriptions = new List<UserSubscription>
        {
            new() { Id = 1, UserId = _userId, SubscriptionPlanId = Guid.NewGuid(), Duration = 1, 
                   DurationType = SubscriptionDurationType.Months, Status = SubscriptionStatus.Active,
                   SubscriptionPlanEntity = new SubscriptionPlan { Name = "Basic" } }
        };
        _mockRepository.Setup(x => x.GetAllByUserIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(subscriptions);

        // Act
        var result = await _handler.GetAsync(CancellationToken.None);

        // Assert
        Assert.Single(result);
        Assert.Equal("Basic", result[0].SubscriptionPlanName);
        Assert.Equal(SubscriptionStatus.Active, result[0].Status);
    }
}