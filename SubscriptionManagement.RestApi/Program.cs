using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SubscriptionManagement.Application.SubscriptionPlans.Queries.GetAll;
using SubscriptionManagement.Application.UserSubscriptions.Commands.ActivateSubscription;
using SubscriptionManagement.Application.UserSubscriptions.Commands.DeactivateSubscription;
using SubscriptionManagement.Application.UserSubscriptions.Queries.GetAll;
using SubscriptionManagement.Domain.Contracts.Application;
using SubscriptionManagement.Infrastructure;
using SubscriptionManagement.RestApi.Providers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Register(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserInfoProvider, HttpUserInfoProvider>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddScoped<IGetAllSubscriptionPlansQueryHandler, GetAllSubscriptionPlansQueryHandler>();
builder.Services.AddScoped<IGetAllUserSubscriptionsQueryHandler, GetAllUserSubscriptionsQueryHandler>();
builder.Services.AddScoped<IActivateSubscriptionCommandHandler, ActivateSubscriptionCommandHandler>();
builder.Services.AddScoped<IDeactivateSubscriptionCommandHandler, DeactivateSubscriptionCommandHandler>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();