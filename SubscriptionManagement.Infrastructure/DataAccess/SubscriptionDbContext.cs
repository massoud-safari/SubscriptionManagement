using Microsoft.EntityFrameworkCore;
using SubscriptionManagement.Domain.Entities;

namespace SubscriptionManagement.Infrastructure.DataAccess;

public class SubscriptionDbContext : DbContext
{
    protected SubscriptionDbContext()
    {
    }

    public SubscriptionDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<SubscriptionPlan>();
        modelBuilder.Entity<UserSubscription>();
    }
}