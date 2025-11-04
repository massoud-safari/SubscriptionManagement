using SubscriptionManagement.Domain.Contracts.Results;

namespace SubscriptionManagement.Application.UserSubscriptions.Commands.ActivateSubscription;

public interface IActivateSubscriptionCommandHandler
{
    Task<Result> ExecuteAsync(ActivateSubscriptionCommand command, CancellationToken cancellationToken);
}