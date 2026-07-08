using ErrorOr;
using GettingGym.Domain.RoomAggregate;
using MediatR;

namespace GettingGym.Application.Rooms.Commands.CreateRoom
{
    public record CreateRoomCommand(
        Guid GymId,
        string RoomName) : IRequest<ErrorOr<Room>>;
}
