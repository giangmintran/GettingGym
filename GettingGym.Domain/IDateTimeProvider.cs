namespace GettingGym.Domain
{
    public interface IDateTimeProvider
    {
        public DateTime UtcNow { get; }
    }
}
