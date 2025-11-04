using Microsoft.AspNetCore.Mvc;
using SubscriptionManagement.Application.SubscriptionPlans.Queries.GetAll;

namespace SubscriptionManagement.RestApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionPlansController : ControllerBase
{
    private readonly IGetAllSubscriptionPlansQueryHandler _getAllSubscriptionPlansQueryHandler;

    public SubscriptionPlansController(IGetAllSubscriptionPlansQueryHandler getAllSubscriptionPlansQueryHandler)
    {
        _getAllSubscriptionPlansQueryHandler = getAllSubscriptionPlansQueryHandler;
    }

    [HttpGet]
    public async Task<ActionResult<List<SubscriptionPlanDto>>> GetAll(CancellationToken cancellationToken)
    {
        var subscriptionPlans = await _getAllSubscriptionPlansQueryHandler.Get(cancellationToken);
        return Ok(subscriptionPlans);
    }
}