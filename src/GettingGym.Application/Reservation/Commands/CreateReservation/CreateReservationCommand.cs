using ErrorOr;
using MediatR;

namespace GettingGym.Application.Reservation.Commands.CreateReservation
{
    public record CreateReservationCommand(
     Guid SessionId,
     Guid ParticipantId) : IRequest<ErrorOr<Success>>;
}
