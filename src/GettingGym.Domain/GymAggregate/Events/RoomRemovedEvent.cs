using GettingGym.Domain.Common;

namespace GettingGym.Domain.GymAggregate.Events
{
    public record RoomRemovedEvent(Gym Gym, Room Room) : IDomainEvent;
}
