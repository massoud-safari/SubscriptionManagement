namespace SubscriptionManagement.Application.UserSubscriptions.Commands.DeactivateSubscription;

public record DeactivateSubscriptionCommand
{
    public int SubscriptionId { get; set; }
}