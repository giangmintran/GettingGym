using GettingGym.Domain.Common;
using GettingGym.Domain.GymAggregate;

namespace GettingGym.Domain.SubscriptionAggregate.Events
{
    public record GymAddedEvent(Subscription Subscription, Gym Gym) : IDomainEvent;
}
