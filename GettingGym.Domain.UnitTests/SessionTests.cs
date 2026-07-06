using FluentAssertions;
using GettingGym.Domain.UnitTests.TestConstants;
using GettingGym.Domain.UnitTests.TestUtils.Participants;
using GettingGym.Domain.UnitTests.TestUtils.Services;
using GettingGym.Domain.UnitTests.TestUtils.Sessions;

namespace GettingGym.Domain.UnitTests
{
    public class SessionTests
    {
        [Fact]
        public void ReserveSpot_WhenNoMoreRoom_ShouldFailReservation()
        {
            //Arrange
            //Create a session with a maximum participants of 1
            var session = SessionFactory.CreateSession(maxParticipants: 1);
            //Create 2 participants
            var participant1 = ParticipantFactory.CreateParticipant(id: Guid.NewGuid(), userId: Guid.NewGuid());
            var participant2 = ParticipantFactory.CreateParticipant(id: Guid.NewGuid(), userId: Guid.NewGuid());

            //Act
            //Add participant 1 to the session
            var result1 = session.ReserveSpot(participant1);
            //Add participant 2 to the session
            var result2 = session.ReserveSpot(participant2);

            //Assert
            //Participant 1 should be added successfully
            result1.IsError.Should().BeFalse();
            //Participant 2 should fail to be added
            result2.IsError.Should().BeTrue();
            result2.FirstError.Should().Be(SessionErrors.CannotHaveReservationsThanParticipants);
        }

        [Fact]
        public void CancelReservation_WhenCancellationIsTooCloseToSession_ShouldFailCancellation()
        {
            //Arrange
            //Create a session with a maximum participants of 1 and a start time of 1 hour from now
            var session = SessionFactory.CreateSession(
                maxParticipants: 1, 
                date: Constants.Session.Date,
                startTime: Constants.Session.StartTime,
                endTime: Constants.Session.EndTime
                );
            //Create a participant
            var participant = ParticipantFactory.CreateParticipant();
            //Reserve a spt for the participant in the session
            //Act
            //Cancel the reservation less than 24 hours before the session
            //Add participant to the session

            var cancellationDateTime = Constants.Session.Date.ToDateTime(TimeOnly.MinValue);
            //Try to cancel the reservation less than 30 minutes before the session starts
            var result = session.ReserveSpot(participant);
            var cancelReservationResult = session.CancelReservation(
                participant, 
                new TestDateTimeProvider(fixedDateTime: cancellationDateTime));
            //Assert
            //Cancellation should fail
            result.IsError.Should().BeFalse();
            cancelReservationResult.IsError.Should().BeTrue();
            cancelReservationResult.FirstError.Should().Be(SessionErrors.CannotCancelReservationTooCloseToSession);
        }
    }
}