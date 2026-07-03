namespace GettingGym.Domain.UnitTests.TestConstants
{
    public static partial class Constants
    {
        public static class Session
        {
            public static readonly Guid Id = Guid.NewGuid();
            public const int MaxParticipants = 10;
            public static readonly DateOnly Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
            public static readonly TimeOnly StartTime = TimeOnly.FromDateTime(DateTime.UtcNow.AddDays(1).AddHours(1));
            public static readonly TimeOnly EndTime = TimeOnly.FromDateTime(DateTime.UtcNow.AddDays(1).AddHours(2));
        }
    }
}
