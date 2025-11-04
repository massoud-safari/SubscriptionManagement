using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using SubscriptionManagement.Application.SubscriptionPlans.Queries.GetAll;
using SubscriptionManagement.Application.UserSubscriptions.Commands.ActivateSubscription;
using SubscriptionManagement.Application.UserSubscriptions.Commands.DeactivateSubscription;
using SubscriptionManagement.Application.UserSubscriptions.Queries.GetAll;

namespace SubscriptionManagement.BlazorApp.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly HttpClient _httpClient;
    private readonly AuthenticationStateProvider _authStateProvider;

    public SubscriptionService(HttpClient httpClient, AuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _authStateProvider = authStateProvider;
    }

    private async Task SetAuthHeaderAsync()
    {
        var authState = await _authStateProvider.GetAuthenticationStateAsync();
        var token = authState.User.FindFirst("access_token")?.Value;
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<List<SubscriptionPlanDto>> GetSubscriptionPlansAsync()
    {
        var response = await _httpClient.GetAsync("api/subscriptionplans");
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<SubscriptionPlanDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
        }
        return new List<SubscriptionPlanDto>();
    }

    public async Task<List<UserSubscriptionDto>> GetUserSubscriptionsAsync()
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.GetAsync("api/usersubscriptions");
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<UserSubscriptionDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
        }
        return new List<UserSubscriptionDto>();
    }

    public async Task<bool> ActivateSubscriptionAsync(Guid planId)
    {
        await SetAuthHeaderAsync();
        var command = new ActivateSubscriptionCommand { SubscriptionId = planId };
        var json = JsonSerializer.Serialize(command);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/usersubscriptions", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeactivateSubscriptionAsync(int subscriptionId)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PatchAsync($"api/usersubscriptions/{subscriptionId}/deactivate", null);
        return response.IsSuccessStatusCode;
    }
}