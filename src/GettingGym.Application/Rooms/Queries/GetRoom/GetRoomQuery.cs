using ErrorOr;
using GettingGym.Domain.RoomAggregate;
using MediatR;

namespace GettingGym.Application.Rooms.Queries.GetRoom
{
    public record GetRoomQuery(
        Guid GymId,
        Guid RoomId) : IRequest<ErrorOr<Room>>;
}
