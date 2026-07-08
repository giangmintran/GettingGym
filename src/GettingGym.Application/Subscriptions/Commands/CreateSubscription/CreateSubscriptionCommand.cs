using ErrorOr;
using GettingGym.Domain.SubscriptionAggregate;
using MediatR;

namespace GettingGym.Application.Subscriptions.Commands.CreateSubscription
{
    public record CreateSubscriptionCommand(SubscriptionType SubscriptionType, Guid AdminId)
     : IRequest<ErrorOr<Subscription>>;
}
