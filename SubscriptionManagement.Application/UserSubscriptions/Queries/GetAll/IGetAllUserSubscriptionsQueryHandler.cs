namespace SubscriptionManagement.Application.UserSubscriptions.Queries.GetAll;

public interface IGetAllUserSubscriptionsQueryHandler
{
    Task<List<UserSubscriptionDto>> GetAsync(CancellationToken cancellationToken);
}