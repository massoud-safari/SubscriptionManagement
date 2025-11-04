using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubscriptionManagement.Application.UserSubscriptions.Commands.ActivateSubscription;
using SubscriptionManagement.Application.UserSubscriptions.Commands.DeactivateSubscription;
using SubscriptionManagement.Application.UserSubscriptions.Queries.GetAll;

namespace SubscriptionManagement.RestApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserSubscriptionsController : ControllerBase
{
    private readonly IGetAllUserSubscriptionsQueryHandler _getAllUserSubscriptionsQueryHandler;
    private readonly IActivateSubscriptionCommandHandler _activateSubscriptionCommandHandler;
    private readonly IDeactivateSubscriptionCommandHandler _deactivateSubscriptionCommandHandler;

    public UserSubscriptionsController(
        IGetAllUserSubscriptionsQueryHandler getAllUserSubscriptionsQueryHandler,
        IActivateSubscriptionCommandHandler activateSubscriptionCommandHandler,
        IDeactivateSubscriptionCommandHandler deactivateSubscriptionCommandHandler)
    {
        _getAllUserSubscriptionsQueryHandler = getAllUserSubscriptionsQueryHandler;
        _activateSubscriptionCommandHandler = activateSubscriptionCommandHandler;
        _deactivateSubscriptionCommandHandler = deactivateSubscriptionCommandHandler;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserSubscriptionDto>>> GetAll(CancellationToken cancellationToken)
    {
        var userSubscriptions = await _getAllUserSubscriptionsQueryHandler.GetAsync(cancellationToken);
        return Ok(userSubscriptions);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ActivateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var result = await _activateSubscriptionCommandHandler.ExecuteAsync(command, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result.Message);
        }

        return Ok(result.Message);
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<ActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        var command = new DeactivateSubscriptionCommand { SubscriptionId = id };
        var result = await _deactivateSubscriptionCommandHandler.ExecuteAsync(command, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(result.Message);
        }

        return Ok(result.Message);
    }
}