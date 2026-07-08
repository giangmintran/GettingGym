using ErrorOr;
using GettingGym.Application.Common.Interfaces;
using GettingGym.Domain.RoomAggregate;
using MediatR;

namespace GettingGym.Application.Rooms.Queries.GetRoom
{
    public class GetRoomQueryHandler : IRequestHandler<GetRoomQuery, ErrorOr<Room>>
    {
        private readonly IGymsRepository _gymsRepository;
        private readonly IRoomsRepository _roomsRepository;

        public GetRoomQueryHandler(IRoomsRepository roomsRepository, IGymsRepository gymsRepository)
        {
            _roomsRepository = roomsRepository;
            _gymsRepository = gymsRepository;
        }

        public async Task<ErrorOr<Room>> Handle(GetRoomQuery query, CancellationToken cancellationToken)
        {
            var gym = await _gymsRepository.GetByIdAsync(query.GymId);

            if (gym is null)
            {
                return Error.NotFound(description: "Gym not found");
            }

            if (!gym.HasRoom(query.RoomId))
            {
                return Error.NotFound(description: "Room not found");
            }

            if (await _roomsRepository.GetByIdAsync(query.RoomId) is not Room room)
            {
                return Error.NotFound(description: "Room not found");
            }

            return room;
        }
    }
}
