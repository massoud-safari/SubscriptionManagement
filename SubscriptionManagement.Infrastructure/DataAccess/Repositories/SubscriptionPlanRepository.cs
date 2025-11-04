using Microsoft.EntityFrameworkCore;
using SubscriptionManagement.Domain.Contracts.Repositories;
using SubscriptionManagement.Domain.Entities;

namespace SubscriptionManagement.Infrastructure.DataAccess.Repositories;

public class SubscriptionPlanRepository : ISubscriptionPlanRepository
{
    private readonly SubscriptionDbContext _dbContext;

    public SubscriptionPlanRepository(
        SubscriptionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<SubscriptionPlan>> GetAll(CancellationToken cancellationToken)
    {
        var plans = await _dbContext.Set<SubscriptionPlan>().AsNoTracking().ToListAsync(cancellationToken);
        return plans;
    }

    public async Task<SubscriptionPlan?> GetById(Guid id, CancellationToken cancellationToken)
    {
        var plan = await _dbContext.Set<SubscriptionPlan>().AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        return plan;
    }
}