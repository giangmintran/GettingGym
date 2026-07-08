using ErrorOr;
using GettingGym.Domain.SessionAggregate;
using MediatR;

namespace GettingGym.Application.Gyms.Queries.ListSession
{
    public record ListSessionsQuery(
    Guid SubscriptionId,
    Guid GymId,
    DateTime? StartDateTime = null,
    DateTime? EndDateTime = null,
    List<SessionCategory>? Categories = null) : IRequest<ErrorOr<List<Session>>>;
}
