using ErrorOr;
using GettingGym.Domain.Common;
using GettingGym.Domain.Common.EventualConsistency;

namespace GettingGym.Domain.SessionAggregate.Events
{
    public record SessionSpotReservedEvent(Session Session, Reservation Reservation) : IDomainEvent
    {
        public static readonly Error ParticipantScheduleUpdateFailed = EventualConsistencyError.From(
            code: "SessionSpotReserved.ParticipantScheduleUpdateFailed",
            description: "Adding session to participant schedule failed");
    }
}
