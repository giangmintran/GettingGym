using GettingGym.Application.Common.Interfaces;
using GettingGym.Domain.Common.EventualConsistency;
using GettingGym.Domain.SessionAggregate.Events;
using MediatR;
using Throw;

namespace GettingGym.Application.Participants.Events
{
    public class SessionSpotReservedEventHandler : INotificationHandler<SessionSpotReservedEvent>
    {
        private readonly IParticipantsRepository _participantsRepository;

        public SessionSpotReservedEventHandler(IParticipantsRepository participantsRepository)
        {
            _participantsRepository = participantsRepository;
        }

        public async Task Handle(SessionSpotReservedEvent notification, CancellationToken cancellationToken)
        {
            var participant = await _participantsRepository.GetByIdAsync(notification.Reservation.ParticipantId);
            participant.ThrowIfNull();

            var updateParticipantScheduleResult = participant.AddToSchedule(notification.Session);

            if (updateParticipantScheduleResult.IsError)
            {
                throw new EventualConsistencyException(
                    SessionSpotReservedEvent.ParticipantScheduleUpdateFailed,
                    updateParticipantScheduleResult.Errors);
            }

            await _participantsRepository.UpdateAsync(participant);
        }
    }
}
