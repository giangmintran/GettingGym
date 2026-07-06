using ErrorOr;

namespace GettingGym.Domain
{
    public class Session
    {
        private readonly Guid _id;
        private readonly Guid _trainerId;
        private readonly List<Guid> _participantIds = new();
        private readonly int _maxParticipation;
        private readonly DateOnly _date;
        private readonly TimeOnly _startTime;
        private readonly TimeOnly _endTime;

        public Session(
            int maxParticipation,
            Guid trainerId,
            DateOnly date,
            TimeOnly startTime,
            TimeOnly endTime,
            Guid? id = null)
        {
            _maxParticipation = maxParticipation;
            _trainerId = trainerId;
            _id = id ?? Guid.NewGuid();
            _date = date;
            _startTime = startTime;
            _endTime = endTime;
        }

        public ErrorOr<Success> CancelReservation(Participant participant, IDateTimeProvider dateTimeProvider)
        {
            //Session time - current time < 24 hours
            if (IsTooCloseSession(dateTimeProvider.UtcNow))
            {
                return SessionErrors.CannotCancelReservationTooCloseToSession;
            }

            if (!_participantIds.Remove(participant.Id))
            {
                return SessionErrors.ReservationNotFound;
            }

            return Result.Success;
        }

        private bool IsTooCloseSession(DateTime utcNow)
        {
            const int MinHours = 24;
            //Session time - current time < 24 hours
            return (_date.ToDateTime(_startTime) - utcNow).TotalHours < MinHours;

        }

        public ErrorOr<Success> ReserveSpot(Participant participant)
        {
            if (_participantIds.Count >= _maxParticipation)
            {
                return SessionErrors.CannotHaveReservationsThanParticipants;
            }
            _participantIds.Add(participant.Id);
            return Result.Success;
        }
    }
}