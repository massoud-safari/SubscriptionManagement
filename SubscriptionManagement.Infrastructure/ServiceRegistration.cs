using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SubscriptionManagement.Domain.Contracts.Repositories;
using SubscriptionManagement.Infrastructure.DataAccess;
using SubscriptionManagement.Infrastructure.DataAccess.Repositories;

namespace SubscriptionManagement.Infrastructure;

public static class ServiceRegistration
{
    public static IServiceCollection Register(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SubscriptionDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseSqlServer(connectionString, sqlConfig => { sqlConfig.EnableRetryOnFailure(); });
        });

        services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
        services.AddScoped<IUserSubscriptionRepository, UserSubscriptionRepository>();

        return services;
    }
}