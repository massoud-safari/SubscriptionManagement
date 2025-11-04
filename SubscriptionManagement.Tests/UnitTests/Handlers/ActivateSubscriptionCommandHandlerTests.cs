using Moq;
using SubscriptionManagement.Application.UserSubscriptions.Commands.ActivateSubscription;
using SubscriptionManagement.Domain.Contracts.Application;
using SubscriptionManagement.Domain.Contracts.Repositories;
using SubscriptionManagement.Domain.Entities;
using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Tests.UnitTests.Handlers;

public class ActivateSubscriptionCommandHandlerTests
{
    private readonly Mock<ISubscriptionPlanRepository> _mockPlanRepository;
    private readonly Mock<IUserSubscriptionRepository> _mockUserRepository;
    private readonly Mock<IUserInfoProvider> _mockUserInfoProvider;
    private readonly ActivateSubscriptionCommandHandler _handler;
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _planId = Guid.NewGuid();

    public ActivateSubscriptionCommandHandlerTests()
    {
        _mockPlanRepository = new Mock<ISubscriptionPlanRepository>();
        _mockUserRepository = new Mock<IUserSubscriptionRepository>();
        _mockUserInfoProvider = new Mock<IUserInfoProvider>();
        _mockUserInfoProvider.Setup(x => x.GetUserId()).Returns(_userId);
        _handler = new ActivateSubscriptionCommandHandler(_mockPlanRepository.Object, _mockUserRepository.Object, _mockUserInfoProvider.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ValidPlan_ReturnsSuccess()
    {
        // Arrange
        var command = new ActivateSubscriptionCommand { SubscriptionId = _planId };
        var plan = new SubscriptionPlan { Id = _planId, IsActive = true, DurationType = SubscriptionDurationType.Months, Duration = 1 };
        _mockPlanRepository.Setup(x => x.GetById(_planId, It.IsAny<CancellationToken>())).ReturnsAsync(plan);
        _mockUserRepository.Setup(x => x.GetLastAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync((UserSubscription?)null);

        // Act
        var result = await _handler.ExecuteAsync(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        _mockUserRepository.Verify(x => x.AddAndSaveAsync(It.IsAny<UserSubscription>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_InactivePlan_ReturnsFailure()
    {
        // Arrange
        var command = new ActivateSubscriptionCommand { SubscriptionId = _planId };
        var plan = new SubscriptionPlan { Id = _planId, IsActive = false };
        _mockPlanRepository.Setup(x => x.GetById(_planId, It.IsAny<CancellationToken>())).ReturnsAsync(plan);

        // Act
        var result = await _handler.ExecuteAsync(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Invalid subscription plan.", result.Message);
    }

    [Fact]
    public async Task ExecuteAsync_ActiveSubscriptionExists_ReturnsFailure()
    {
        // Arrange
        var command = new ActivateSubscriptionCommand { SubscriptionId = _planId };
        var plan = new SubscriptionPlan { Id = _planId, IsActive = true };
        var activeSubscription = new UserSubscription { Status = SubscriptionStatus.Active };
        _mockPlanRepository.Setup(x => x.GetById(_planId, It.IsAny<CancellationToken>())).ReturnsAsync(plan);
        _mockUserRepository.Setup(x => x.GetLastAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(activeSubscription);

        // Act
        var result = await _handler.ExecuteAsync(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("You already have an active subscription.", result.Message);
    }
}