using SubscriptionManagement.Domain.Contracts.Repositories;

namespace SubscriptionManagement.Application.SubscriptionPlans.Queries.GetAll;

public class GetAllSubscriptionPlansQueryHandler : IGetAllSubscriptionPlansQueryHandler
{
    private readonly ISubscriptionPlanRepository _subscriptionPlanRepository;

    public GetAllSubscriptionPlansQueryHandler(
        ISubscriptionPlanRepository subscriptionPlanRepository)
    {
        _subscriptionPlanRepository = subscriptionPlanRepository;
    }

    public async Task<List<SubscriptionPlanDto>> Get(CancellationToken cancelToken)
    {
        var plans = await _subscriptionPlanRepository.GetAll(cancelToken);
        return plans.Select(p => new SubscriptionPlanDto()
        {
            Id = p.Id,
            Name = p.Name,
            DurationType = p.DurationType,
            Duration = p.Duration
        }).ToList();
    }
}