using Microsoft.EntityFrameworkCore;
using SubscriptionManagement.Domain.Entities;
using SubscriptionManagement.Domain.Enums;
using SubscriptionManagement.Infrastructure.DataAccess;
using SubscriptionManagement.Infrastructure.DataAccess.Repositories;

namespace SubscriptionManagement.Tests.IntegrationTests;

public class UserSubscriptionRepositoryTests : IDisposable
{
    private readonly SubscriptionDbContext _context;
    private readonly UserSubscriptionRepository _repository;
    private readonly Guid _userId = Guid.NewGuid();

    public UserSubscriptionRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<SubscriptionDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new SubscriptionDbContext(options);
        _repository = new UserSubscriptionRepository(_context);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_ReturnsUserSubscriptions()
    {
        // Arrange
        var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Name = "Test Plan", IsActive = true };
        var subscription = UserSubscription.Create(plan.Id, _userId, SubscriptionDurationType.Months, 1);
        subscription.SubscriptionPlanEntity = plan;
        
        _context.Set<SubscriptionPlan>().Add(plan);
        _context.Set<UserSubscription>().Add(subscription);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllByUserIdAsync(_userId, CancellationToken.None);

        // Assert
        Assert.Single(result);
        Assert.Equal(_userId, result[0].UserId);
        Assert.NotNull(result[0].SubscriptionPlanEntity);
    }

    [Fact]
    public async Task GetLastAsync_ReturnsLatestSubscription()
    {
        // Arrange
        var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Name = "Test Plan", IsActive = true };
        var subscription1 = UserSubscription.Create(plan.Id, _userId, SubscriptionDurationType.Months, 1);
        var subscription2 = UserSubscription.Create(plan.Id, _userId, SubscriptionDurationType.Months, 1);
        
        _context.Set<SubscriptionPlan>().Add(plan);
        _context.Set<UserSubscription>().AddRange(subscription1, subscription2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetLastAsync(_userId, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(_userId, result.UserId);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}