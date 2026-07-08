using GettingGym.Domain.Common;
using GettingGym.Domain.SubscriptionAggregate;

namespace GettingGym.Domain.AdminAggregate.Events
{
    public record SubscriptionSetEvent(Admin Admin, Subscription Subscription) : IDomainEvent;
}
