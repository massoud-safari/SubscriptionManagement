namespace SubscriptionManagement.Application.UserSubscriptions.Commands.ActivateSubscription;

public record ActivateSubscriptionCommand
{
    public Guid SubscriptionId { get; set; }
}