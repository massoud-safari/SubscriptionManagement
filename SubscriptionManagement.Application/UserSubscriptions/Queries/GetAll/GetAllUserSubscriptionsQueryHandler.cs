using SubscriptionManagement.Domain.Contracts.Application;
using SubscriptionManagement.Domain.Contracts.Repositories;

namespace SubscriptionManagement.Application.UserSubscriptions.Queries.GetAll;

public class GetAllUserSubscriptionsQueryHandler : IGetAllUserSubscriptionsQueryHandler
{
    private readonly IUserSubscriptionRepository _userSubscriptionRepository;
    private readonly IUserInfoProvider _userInfoProvider;

    public GetAllUserSubscriptionsQueryHandler(
        IUserSubscriptionRepository userSubscriptionRepository,
        IUserInfoProvider userInfoProvider)
    {
        _userSubscriptionRepository = userSubscriptionRepository;
        _userInfoProvider = userInfoProvider;
    }

    public async Task<List<UserSubscriptionDto>> GetAsync(CancellationToken cancellationToken)
    {
        var subscriptions = await _userSubscriptionRepository.GetAllByUserIdAsync(_userInfoProvider.GetUserId(), cancellationToken);
        return subscriptions.Select(s => new UserSubscriptionDto
        {
            Id = s.Id,
            UserId = s.UserId,
            SubscriptionPlanId = s.SubscriptionPlanId,
            SubscriptionPlanName = s.SubscriptionPlanEntity?.Name ?? string.Empty,
            Duration = s.Duration,
            DurationType = s.DurationType,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            CancelDate = s.CancelDate,
            Status = s.Status
        }).ToList();
    }
}