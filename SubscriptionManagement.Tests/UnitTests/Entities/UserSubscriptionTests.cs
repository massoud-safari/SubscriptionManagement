using SubscriptionManagement.Domain.Entities;
using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Tests.UnitTests.Entities;

public class UserSubscriptionTests
{
    [Fact]
    public void Create_SetsPropertiesCorrectly()
    {
        // Arrange
        var planId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        // Act
        var subscription = UserSubscription.Create(planId, userId, SubscriptionDurationType.Months, 3);

        // Assert
        Assert.Equal(planId, subscription.SubscriptionPlanId);
        Assert.Equal(userId, subscription.UserId);
        Assert.Equal(SubscriptionStatus.Active, subscription.Status);
        Assert.Equal(3, subscription.Duration);
        Assert.True(subscription.StartDate <= DateTime.UtcNow);
        Assert.True(subscription.EndDate > subscription.StartDate);
    }

    [Fact]
    public void Cancel_UpdatesStatusAndCancelDate()
    {
        // Arrange
        var subscription = UserSubscription.Create(Guid.NewGuid(), Guid.NewGuid(), SubscriptionDurationType.Months, 1);

        // Act
        subscription.Cancel();

        // Assert
        Assert.Equal(SubscriptionStatus.Cancelled, subscription.Status);
        Assert.NotNull(subscription.CancelDate);
        Assert.True(subscription.CancelDate <= DateTime.UtcNow);
    }
}