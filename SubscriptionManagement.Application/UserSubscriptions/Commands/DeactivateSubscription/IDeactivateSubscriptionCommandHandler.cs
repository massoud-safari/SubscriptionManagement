using SubscriptionManagement.Domain.Contracts.Results;

namespace SubscriptionManagement.Application.UserSubscriptions.Commands.DeactivateSubscription;

public interface IDeactivateSubscriptionCommandHandler
{
    Task<Result> ExecuteAsync(DeactivateSubscriptionCommand command, CancellationToken cancellationToken);
}