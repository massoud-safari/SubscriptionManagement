using System.ComponentModel.DataAnnotations.Schema;
using SubscriptionManagement.Domain.Enums;

namespace SubscriptionManagement.Domain.Entities;

public class UserSubscription
{
    public int Id { get; set; }
    public Guid UserId { get; set; }

    [ForeignKey(nameof(SubscriptionPlanEntity))]
    public Guid SubscriptionPlanId { get; set; }

    public SubscriptionPlan SubscriptionPlanEntity { get; set; }
    public short Duration { get; set; }
    public SubscriptionDurationType DurationType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? CancelDate { get; set; }
    public SubscriptionStatus Status { get; set; }

    public void Cancel()
    {
        Status = SubscriptionStatus.Cancelled;
        CancelDate = DateTime.UtcNow;
    }

    private static DateTime GetEndDate(SubscriptionDurationType durationType, short duration)
    {
        return durationType switch

        {
            SubscriptionDurationType.Days => DateTime.UtcNow.AddDays(duration),
            SubscriptionDurationType.Months => DateTime.UtcNow.AddMonths(duration),
            SubscriptionDurationType.Years => DateTime.UtcNow.AddYears(duration),
            _ => throw new ArgumentOutOfRangeException(nameof(durationType), durationType, null)
        };
    }

    public static UserSubscription Create(Guid subscriptionPlanId, Guid userId, SubscriptionDurationType durationType, short duration)
    {
        var entity = new UserSubscription()
        {
            SubscriptionPlanId = subscriptionPlanId,
            StartDate = DateTime.UtcNow,
            EndDate = GetEndDate(durationType, duration),
            Status = SubscriptionStatus.Active,
            UserId = userId,
            Duration = duration,
            DurationType = SubscriptionDurationType.Days
        };

        return entity;
    }
}