using ErrorOr;
using MediatR;

namespace GettingGym.Application.Rooms.Commands.DeleteRoom
{
    public record DeleteRoomCommand(Guid GymId, Guid RoomId)
    : IRequest<ErrorOr<Deleted>>;
}
