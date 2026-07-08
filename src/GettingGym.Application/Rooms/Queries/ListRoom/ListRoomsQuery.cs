using ErrorOr;
using GettingGym.Domain.RoomAggregate;
using MediatR;

namespace GettingGym.Application.Rooms.Queries.ListRoom
{
    public record ListRoomsQuery(Guid GymId) : IRequest<ErrorOr<List<Room>>>;
}
