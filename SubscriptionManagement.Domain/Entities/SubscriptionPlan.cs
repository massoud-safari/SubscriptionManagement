using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Domain.Entities;

public class SubscriptionPlan
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public short Duration { get; set; }
    public SubscriptionDurationType DurationType { get; set; }
    public bool IsActive { get; set; }
}