using Moq;
using SubscriptionManagement.Application.UserSubscriptions.Commands.DeactivateSubscription;
using SubscriptionManagement.Domain.Contracts.Application;
using SubscriptionManagement.Domain.Contracts.Repositories;
using SubscriptionManagement.Domain.Entities;
using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Tests.UnitTests.Handlers;

public class DeactivateSubscriptionCommandHandlerTests
{
    private readonly Mock<IUserSubscriptionRepository> _mockRepository;
    private readonly Mock<IUserInfoProvider> _mockUserInfoProvider;
    private readonly DeactivateSubscriptionCommandHandler _handler;
    private readonly Guid _userId = Guid.NewGuid();

    public DeactivateSubscriptionCommandHandlerTests()
    {
        _mockRepository = new Mock<IUserSubscriptionRepository>();
        _mockUserInfoProvider = new Mock<IUserInfoProvider>();
        _mockUserInfoProvider.Setup(x => x.GetUserId()).Returns(_userId);
        _handler = new DeactivateSubscriptionCommandHandler(_mockRepository.Object, _mockUserInfoProvider.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ValidActiveSubscription_ReturnsSuccess()
    {
        // Arrange
        var command = new DeactivateSubscriptionCommand { SubscriptionId = 1 };
        var subscription = new UserSubscription { Id = 1, UserId = _userId, Status = SubscriptionStatus.Active };
        _mockRepository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(subscription);

        // Act
        var result = await _handler.ExecuteAsync(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(SubscriptionStatus.Cancelled, subscription.Status);
        _mockRepository.Verify(x => x.UpdateAndSaveAsync(subscription, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_SubscriptionNotFound_ReturnsFailure()
    {
        // Arrange
        var command = new DeactivateSubscriptionCommand { SubscriptionId = 1 };
        _mockRepository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((UserSubscription?)null);

        // Act
        var result = await _handler.ExecuteAsync(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Subscription not found.", result.Message);
    }

    [Fact]
    public async Task ExecuteAsync_NotOwner_ReturnsFailure()
    {
        // Arrange
        var command = new DeactivateSubscriptionCommand { SubscriptionId = 1 };
        var subscription = new UserSubscription { Id = 1, UserId = Guid.NewGuid(), Status = SubscriptionStatus.Active };
        _mockRepository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(subscription);

        // Act
        var result = await _handler.ExecuteAsync(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("You can only deactivate your own subscriptions.", result.Message);
    }

    [Fact]
    public async Task ExecuteAsync_InactiveSubscription_ReturnsFailure()
    {
        // Arrange
        var command = new DeactivateSubscriptionCommand { SubscriptionId = 1 };
        var subscription = new UserSubscription { Id = 1, UserId = _userId, Status = SubscriptionStatus.Cancelled };
        _mockRepository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(subscription);

        // Act
        var result = await _handler.ExecuteAsync(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Only active subscriptions can be deactivated.", result.Message);
    }
}