using SubscriptionManagement.Application.SubscriptionPlans.Queries.GetAll;
using SubscriptionManagement.Application.UserSubscriptions.Queries.GetAll;

namespace SubscriptionManagement.BlazorApp.Services;

public interface ISubscriptionService
{
    Task<List<SubscriptionPlanDto>> GetSubscriptionPlansAsync();
    Task<List<UserSubscriptionDto>> GetUserSubscriptionsAsync();
    Task<bool> ActivateSubscriptionAsync(Guid planId);
    Task<bool> DeactivateSubscriptionAsync(int subscriptionId);
}