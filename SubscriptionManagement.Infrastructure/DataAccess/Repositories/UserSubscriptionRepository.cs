using Microsoft.EntityFrameworkCore;
using SubscriptionManagement.Domain.Contracts.Repositories;
using SubscriptionManagement.Domain.Entities;

namespace SubscriptionManagement.Infrastructure.DataAccess.Repositories;

public class UserSubscriptionRepository : IUserSubscriptionRepository
{
    private readonly SubscriptionDbContext _dbContext;

    public UserSubscriptionRepository(
        SubscriptionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserSubscription?> GetLastAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Set<UserSubscription>().Where(us => us.UserId == userId).OrderByDescending(us => us.StartDate).FirstOrDefaultAsync(cancellationToken);
    }
    
    public async Task AddAndSaveAsync(UserSubscription userSubscription, CancellationToken cancellationToken)
    {
        await _dbContext.Set<UserSubscription>().AddAsync(userSubscription, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<UserSubscription>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Set<UserSubscription>()
            .Include(us => us.SubscriptionPlanEntity)
            .Where(us => us.UserId == userId)
            .OrderByDescending(us => us.StartDate)
            .ToListAsync(cancellationToken);
    }
}