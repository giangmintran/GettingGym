using ErrorOr;
using GettingGym.Domain.GymAggregate;
using MediatR;

namespace GettingGym.Application.Gyms.Queries.ListGyms
{
    public record ListGymsQuery(Guid SubscriptionId) : IRequest<ErrorOr<List<Gym>>>;
}
