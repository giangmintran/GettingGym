using GettingGym.Application.Common.Interfaces;
using GettingGym.Domain.RoomAggregate.Events;
using MediatR;

namespace GettingGym.Application.Sessions.Events
{
    public class SessionScheduledEventHandler : INotificationHandler<SessionScheduledEvent>
    {
        private readonly ISessionsRepository _sessionsRepository;

        public SessionScheduledEventHandler(ISessionsRepository sessionsRepository)
        {
            _sessionsRepository = sessionsRepository;
        }

        public async Task Handle(SessionScheduledEvent notification, CancellationToken cancellationToken)
        {
            await _sessionsRepository.AddSessionAsync(notification.Session);
        }
    }
}
