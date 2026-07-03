using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GettingGym.Domain.UnitTests.TestUtils.Services
{
    public class TestDateTimeProvider : IDateTimeProvider
    {
        private readonly DateTime? _fixedDateTime;
        public TestDateTimeProvider(DateTime? fixedDateTime = null)
        {
            _fixedDateTime = fixedDateTime ?? DateTime.UtcNow;
        }

        public DateTime UtcNow => _fixedDateTime ?? DateTime.UtcNow;
    }
}
