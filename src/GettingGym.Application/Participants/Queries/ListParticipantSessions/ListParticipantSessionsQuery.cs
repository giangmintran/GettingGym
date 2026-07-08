using ErrorOr;
using GettingGym.Domain.SessionAggregate;
using MediatR;

namespace GettingGym.Application.Participants.Queries.ListParticipantSessions
{

    public record ListParticipantSessionsQuery(
            Guid ParticipantId,
            DateTime? StartDateTime = null,
            DateTime? EndDateTime = null) : IRequest<ErrorOr<List<Session>>>;
}
