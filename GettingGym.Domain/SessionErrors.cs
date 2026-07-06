using ErrorOr;

namespace GettingGym.Domain
{
    public static class SessionErrors
    {
        public readonly static Error CannotHaveReservationsThanParticipants = Error.Validation(
            code: "Session.CannotHaveReservationsThanParticipants",
            description: "Cannot have more reservations than the maximum allowed."
        );

        public readonly static Error SessionNotFound = Error.NotFound(
            code: "Session.NotFound",
            description: "Session not found."
        );

        public readonly static Error CannotCancelReservationTooCloseToSession = Error.Validation(
            code: "Session.CannotCancelReservationTooCloseToSession",
            description: "Cannot cancel reservation less than 24 hours before the session."
        );
    }
}
