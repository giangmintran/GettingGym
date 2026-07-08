using GettingGym.Application.Common.Interfaces;
using GettingGym.Domain.GymAggregate.Events;
using MediatR;

namespace GettingGym.Application.Rooms.Events
{
    public class RoomRemovedEventHandler : INotificationHandler<RoomRemovedEvent>
    {
        private readonly IRoomsRepository _roomsRepository;

        public RoomRemovedEventHandler(IRoomsRepository roomsRepository)
        {
            _roomsRepository = roomsRepository;
        }

        public async Task Handle(RoomRemovedEvent notification, CancellationToken cancellationToken)
        {
            await _roomsRepository.RemoveAsync(notification.Room);
        }
    }
}
