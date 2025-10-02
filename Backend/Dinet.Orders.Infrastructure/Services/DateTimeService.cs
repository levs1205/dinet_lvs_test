using Dinet.Orders.Application.Common.Interfaces;

namespace Dinet.Orders.Infrastructure.Services
{
    public class DateTimeService : IDateTimeService
    {
        public DateTime Now => DateTime.Now;
        public DateTime UtcNow => DateTime.UtcNow;

        public DateTime ToLocalTime(DateTime utcDateTime)
        {
            return utcDateTime.ToLocalTime();
        }

        public DateTime ToUtcTime(DateTime localDateTime)
        {
            return localDateTime.ToUniversalTime();
        }
    }
}