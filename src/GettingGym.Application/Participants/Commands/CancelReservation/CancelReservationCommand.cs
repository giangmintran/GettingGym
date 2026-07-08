using ErrorOr;
using MediatR;

namespace GettingGym.Application.Participants.Commands.CancelReservation
{
    public record CancelReservationCommand(Guid ParticipantId, Guid SessionId) : IRequest<ErrorOr<Deleted>>;
}
