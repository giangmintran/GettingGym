using ErrorOr;
using GettingGym.Domain.AdminAggregate.Events;
using GettingGym.Domain.Common;
using GettingGym.Domain.SubscriptionAggregate;

namespace GettingGym.Domain.AdminAggregate
{
    public class Admin : AggregateRoot
    {
        public Guid UserId { get; }
        public Guid? SubscriptionId { get; private set; }

        public Admin(
            Guid userId,
            Guid? subscriptionId = null,
            Guid? id = null)
            : base(id ?? Guid.NewGuid())
        {
            UserId = userId;
            SubscriptionId = subscriptionId;
        }

        public ErrorOr<Success> SetSubscription(Subscription subscription)
        {
            if (SubscriptionId.HasValue)
            {
                return Error.Conflict(description: "Admin already has an active subscription");
            }

            SubscriptionId = subscription.Id;

            _domainEvents.Add(new SubscriptionSetEvent(this, subscription));

            return Result.Success;
        }

        private Admin() { }
    }
}
