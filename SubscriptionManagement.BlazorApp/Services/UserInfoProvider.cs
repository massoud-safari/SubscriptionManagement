using Microsoft.AspNetCore.Components.Authorization;
using SubscriptionManagement.Domain.Contracts.Application;
using System.Security.Claims;

namespace SubscriptionManagement.BlazorApp.Services;

public class UserInfoProvider : IUserInfoProvider
{
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public UserInfoProvider(AuthenticationStateProvider authenticationStateProvider)
    {
        _authenticationStateProvider = authenticationStateProvider;
    }

    public Guid GetUserId()
    {
        var authState = _authenticationStateProvider.GetAuthenticationStateAsync().Result;
        var userIdClaim = authState.User.FindFirst("user_id")?.Value;
        
        if (Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }

        // Return a default user ID for demo purposes
        return Guid.Parse("11111111-1111-1111-1111-111111111111");
    }
}