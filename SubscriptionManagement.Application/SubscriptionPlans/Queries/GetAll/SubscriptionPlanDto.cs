using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Application.SubscriptionPlans.Queries.GetAll;

public record SubscriptionPlanDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public SubscriptionDurationType DurationType { get; set; }
    public short Duration { get; set; }
}