using GettingGym.Domain.Common;
using GettingGym.Domain.RoomAggregate;

namespace GettingGym.Domain.GymAggregate.Events
{
    public record RoomRemovedEvent(Gym Gym, Room Room) : IDomainEvent;
}
