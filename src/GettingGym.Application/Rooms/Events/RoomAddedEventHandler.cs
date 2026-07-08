using GettingGym.Application.Common.Interfaces;
using GettingGym.Domain.GymAggregate.Events;
using MediatR;

namespace GettingGym.Application.Rooms.Events
{
    public class RoomAddedEventHandler : INotificationHandler<RoomAddedEvent>
    {
        private readonly IRoomsRepository _roomsRepository;

        public RoomAddedEventHandler(IRoomsRepository roomsRepository)
        {
            _roomsRepository = roomsRepository;
        }

        public async Task Handle(RoomAddedEvent notification, CancellationToken cancellationToken)
        {
            await _roomsRepository.AddRoomAsync(notification.Room);
        }
    }
}
