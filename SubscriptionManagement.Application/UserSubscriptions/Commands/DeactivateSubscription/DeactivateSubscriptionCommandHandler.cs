using SubscriptionManagement.Domain.Contracts.Application;
using SubscriptionManagement.Domain.Contracts.Repositories;
using SubscriptionManagement.Domain.Contracts.Results;
using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Application.UserSubscriptions.Commands.DeactivateSubscription;

public class DeactivateSubscriptionCommandHandler : IDeactivateSubscriptionCommandHandler
{
    private readonly IUserSubscriptionRepository _userSubscriptionRepository;
    private readonly IUserInfoProvider _userInfoProvider;

    public DeactivateSubscriptionCommandHandler(
        IUserSubscriptionRepository userSubscriptionRepository,
        IUserInfoProvider userInfoProvider)
    {
        _userSubscriptionRepository = userSubscriptionRepository;
        _userInfoProvider = userInfoProvider;
    }

    public async Task<Result> ExecuteAsync(DeactivateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var subscription = await _userSubscriptionRepository.GetByIdAsync(command.SubscriptionId, cancellationToken);
        if (subscription == null)
        {
            return Result.Failure("Subscription not found.");
        }

        if (subscription.UserId != _userInfoProvider.GetUserId())
        {
            return Result.Failure("You can only deactivate your own subscriptions.");
        }

        if (subscription.Status != SubscriptionStatus.Active)
        {
            return Result.Failure("Only active subscriptions can be deactivated.");
        }

        subscription.Cancel();
        await _userSubscriptionRepository.UpdateAndSaveAsync(subscription, cancellationToken);
        
        return Result.Success("Subscription deactivated successfully.");
    }
}