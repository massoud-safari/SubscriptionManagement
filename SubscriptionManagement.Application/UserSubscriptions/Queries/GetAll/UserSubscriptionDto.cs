using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Application.UserSubscriptions.Queries.GetAll;

public record UserSubscriptionDto
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public Guid SubscriptionPlanId { get; set; }
    public string SubscriptionPlanName { get; set; }
    public short Duration { get; set; }
    public SubscriptionDurationType DurationType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? CancelDate { get; set; }
    public SubscriptionStatus Status { get; set; }
}