using GettingGym.Domain.Common;
using GettingGym.Domain.RoomAggregate;

namespace GettingGym.Domain.GymAggregate.Events
{
    public record RoomAddedEvent(Gym Gym, Room Room) : IDomainEvent;
}
