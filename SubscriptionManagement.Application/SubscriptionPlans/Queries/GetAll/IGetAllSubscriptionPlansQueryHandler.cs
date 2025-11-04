namespace SubscriptionManagement.Application.SubscriptionPlans.Queries.GetAll;

public interface IGetAllSubscriptionPlansQueryHandler
{
    Task<List<SubscriptionPlanDto>> Get(CancellationToken cancelToken);
}