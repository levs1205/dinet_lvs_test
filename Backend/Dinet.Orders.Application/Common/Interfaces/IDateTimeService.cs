namespace Dinet.Orders.Application.Common.Interfaces
{
    public interface IDateTimeService
    {
        DateTime Now { get; }
        DateTime UtcNow { get; }
        DateTime ToLocalTime(DateTime utcDateTime);
        DateTime ToUtcTime(DateTime localDateTime);
    }
}