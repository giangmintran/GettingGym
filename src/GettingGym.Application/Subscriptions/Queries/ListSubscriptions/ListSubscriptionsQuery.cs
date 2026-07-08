using ErrorOr;
using GettingGym.Domain.SubscriptionAggregate;
using MediatR;

namespace GettingGym.Application.Subscriptions.Queries.ListSubscriptions
{
    public record ListSubscriptionsQuery() : IRequest<ErrorOr<List<Subscription>>>;
}
