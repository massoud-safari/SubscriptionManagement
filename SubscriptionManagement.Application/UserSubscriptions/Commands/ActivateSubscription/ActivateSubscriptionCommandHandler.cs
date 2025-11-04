using SubscriptionManagement.Domain.Contracts.Application;
using SubscriptionManagement.Domain.Contracts.Repositories;
using SubscriptionManagement.Domain.Contracts.Results;
using SubscriptionManagement.Domain.Entities;
using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Application.UserSubscriptions.Commands.ActivateSubscription;

public class ActivateSubscriptionCommandHandler : IActivateSubscriptionCommandHandler
{
    private readonly ISubscriptionPlanRepository _subscriptionPlanRepository;
    private readonly IUserSubscriptionRepository _userSubscriptionRepository;
    private readonly IUserInfoProvider _userInfoProvider;

    public ActivateSubscriptionCommandHandler(
        ISubscriptionPlanRepository subscriptionPlanRepository,
        IUserSubscriptionRepository userSubscriptionRepository,
        IUserInfoProvider userInfoProvider)
    {
        _subscriptionPlanRepository = subscriptionPlanRepository;
        _userSubscriptionRepository = userSubscriptionRepository;
        _userInfoProvider = userInfoProvider;
    }

    public async Task<Result> ExecuteAsync(ActivateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var subscriptionPlan = await _subscriptionPlanRepository.GetById(command.SubscriptionId, cancellationToken);
        if (!subscriptionPlan.IsActive)
        {
            return Result.Failure("Invalid subscription plan.");
        }

        var lastSubscription = await _userSubscriptionRepository.GetLastAsync(_userInfoProvider.GetUserId(), cancellationToken);
        if (lastSubscription is { Status: SubscriptionStatus.Active })
        {
            return Result.Failure("You already have an active subscription.");
        }

        var userSubscription = UserSubscription.Create(
            command.SubscriptionId, _userInfoProvider.GetUserId(), subscriptionPlan.DurationType, subscriptionPlan.Duration);

        await _userSubscriptionRepository.AddAndSaveAsync(userSubscription, cancellationToken);
        return Result.Success();
    }
}