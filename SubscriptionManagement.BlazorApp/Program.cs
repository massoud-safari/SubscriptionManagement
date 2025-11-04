using Microsoft.AspNetCore.Components.Authorization;
using SubscriptionManagement.BlazorApp.Services;
using SubscriptionManagement.Domain.Contracts.Application;
using SubscriptionManagement.Infrastructure;
using SubscriptionManagement.Application.SubscriptionPlans.Queries.GetAll;
using SubscriptionManagement.Application.UserSubscriptions.Commands.ActivateSubscription;
using SubscriptionManagement.Application.UserSubscriptions.Commands.DeactivateSubscription;
using SubscriptionManagement.Application.UserSubscriptions.Queries.GetAll;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Add authentication
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddAuthorizationCore();

// Add application services
builder.Services.Register(builder.Configuration);
builder.Services.AddScoped<IUserInfoProvider, UserInfoProvider>();
builder.Services.AddScoped<IGetAllSubscriptionPlansQueryHandler, GetAllSubscriptionPlansQueryHandler>();
builder.Services.AddScoped<IGetAllUserSubscriptionsQueryHandler, GetAllUserSubscriptionsQueryHandler>();
builder.Services.AddScoped<IActivateSubscriptionCommandHandler, ActivateSubscriptionCommandHandler>();
builder.Services.AddScoped<IDeactivateSubscriptionCommandHandler, DeactivateSubscriptionCommandHandler>();

// Add HTTP client for API calls
builder.Services.AddHttpClient<ISubscriptionService, SubscriptionService>(client =>
{
    var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7001/";
    client.BaseAddress = new Uri(apiBaseUrl);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
