namespace SubscriptionManagement.Domain.Contracts.Application;

public interface IUserInfoProvider
{
    Guid GetUserId();
}