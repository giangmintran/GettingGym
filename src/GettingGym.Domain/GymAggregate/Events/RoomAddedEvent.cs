using GettingGym.Domain.Common;

namespace GettingGym.Domain.GymAggregate.Events
{
    public record RoomAddedEvent(Gym Gym, Room Room) : IDomainEvent;
}
