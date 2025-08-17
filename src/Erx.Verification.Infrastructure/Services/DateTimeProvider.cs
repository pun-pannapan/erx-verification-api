using Erx.Verification.Application.Interfaces;
using System;
using System.Globalization;

namespace Erx.Verification.Infrastructure.Services
{
    internal class DateTimeProvider : IDateTimeProvider
    {
        private readonly string[] _supportedDateTimeFormat = { "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd", "d MMM. yyyy" };
        public DateTime UtcNow => DateTime.UtcNow;
        public DateTime ThaiTime => UtcNow.AddHours(7);
        public DateTime ConvertTimestampToUtcDateTime(long ticks) => new(ticks);
        public DateTime ConvertTimestampToThaiDateTime(long ticks) => new DateTime(ticks).AddHours(7);

        public DateTime Parse(string datetime)
        {
            if (string.IsNullOrWhiteSpace(datetime)) return default;
            var result =
                DateTime.TryParseExact(datetime, _supportedDateTimeFormat, null, DateTimeStyles.None, out var dt)
                    ? dt
                    : default;

            return result;
        }

        public bool TryParse(string datetime, out DateTime d)
        {
            if (string.IsNullOrWhiteSpace(datetime))
            {
                d = DateTime.MinValue;
                return false;
            }
            var result = DateTime.TryParseExact(datetime, _supportedDateTimeFormat, null, DateTimeStyles.None, out var dt);
            d = dt;
            return result;
        }

        public long ConvertToEpochTimestamp(DateTime datetime)
        {
            var t = datetime - new DateTime(1970, 1, 1);
            return (long)t.TotalSeconds;
        }
    }
}
