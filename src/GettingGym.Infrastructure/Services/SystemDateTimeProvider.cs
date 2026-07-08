using GettingGym.Domain.Common.Interfaces;

namespace GettingGym.Infrastructure.Services
{
    public class SystemDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
