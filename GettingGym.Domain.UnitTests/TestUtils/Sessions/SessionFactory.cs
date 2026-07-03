using GettingGym.Domain.UnitTests.TestConstants;
using GettingGym.Domain;

namespace GettingGym.Domain.UnitTests.TestUtils.Sessions
{
    public class SessionFactory
    {
        public static Session CreateSession(
            int maxParticipants = Constants.Session.MaxParticipants,
            Guid? id = null,
            DateOnly? date = null,
            TimeOnly? startTime = null,
            TimeOnly? endTime = null
            )
        {
            return new Session(
                maxParticipants,
                trainerId: Constants.Trainer.Id,
                id: id ?? Constants.Session.Id,
                date: date ?? Constants.Session.Date,
                startTime: startTime ?? Constants.Session.StartTime,
                endTime: endTime ?? Constants.Session.EndTime);
        }
    }
}