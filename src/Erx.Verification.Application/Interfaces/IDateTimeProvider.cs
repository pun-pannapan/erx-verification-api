using System;

namespace Erx.Verification.Application.Interfaces
{
    public interface IDateTimeProvider
    {
        DateTime UtcNow { get; }
        DateTime ThaiTime { get; }
        DateTime ConvertTimestampToUtcDateTime(long ticks);
        DateTime ConvertTimestampToThaiDateTime(long ticks);
        DateTime Parse(string datetime);
        bool TryParse(string datetime, out DateTime d);
        long ConvertToEpochTimestamp(DateTime datetime);
    }
}
