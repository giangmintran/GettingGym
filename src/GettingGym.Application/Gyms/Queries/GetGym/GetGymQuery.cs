using ErrorOr;
using GettingGym.Domain.GymAggregate;
using MediatR;

namespace GettingGym.Application.Gyms.Queries.GetGym
{
    public record GetGymQuery(Guid SubscriptionId, Guid GymId) : IRequest<ErrorOr<Gym>>;
}
