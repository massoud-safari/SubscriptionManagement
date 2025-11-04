using SubscriptionManagement.Domain.Entities;

namespace SubscriptionManagement.Domain.Contracts.Repositories;

public interface ISubscriptionPlanRepository
{
    Task<List<SubscriptionPlan>> GetAll(CancellationToken cancellationToken);
    Task<SubscriptionPlan?> GetById(Guid id, CancellationToken cancellationToken);
}