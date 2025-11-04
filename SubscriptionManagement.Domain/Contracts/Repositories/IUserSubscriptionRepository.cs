using SubscriptionManagement.Domain.Entities;

namespace SubscriptionManagement.Domain.Contracts.Repositories;

public interface IUserSubscriptionRepository
{
    Task<UserSubscription?> GetLastAsync(Guid userId, CancellationToken cancellationToken);
    Task AddAndSaveAsync(UserSubscription userSubscription, CancellationToken cancellationToken);
    Task<List<UserSubscription>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<UserSubscription?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task UpdateAndSaveAsync(UserSubscription userSubscription, CancellationToken cancellationToken);
}