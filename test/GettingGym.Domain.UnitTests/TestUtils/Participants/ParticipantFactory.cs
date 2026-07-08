using GettingGym.Domain.ParticipantAggregate;
using GettingGym.Domain.UnitTests.TestConstants;

namespace GettingGym.Domain.UnitTests.TestUtils.Participants
{
    public static class ParticipantFactory
    {
        public static Participant CreateParticipant(Guid? id = null, Guid? userId = null)
        {
            return new Participant(
                userId: userId ?? Constants.User.Id,
                id: id ?? Constants.Participant.Id);
        }
    }
}
