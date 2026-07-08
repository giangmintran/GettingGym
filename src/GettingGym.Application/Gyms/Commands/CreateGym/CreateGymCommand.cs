using ErrorOr;
using GettingGym.Domain.GymAggregate;
using MediatR;

namespace GettingGym.Application.Gyms.Commands.CreateGym
{
    public record CreateGymCommand(string Name, Guid SubscriptionId) : IRequest<ErrorOr<Gym>>;
}
