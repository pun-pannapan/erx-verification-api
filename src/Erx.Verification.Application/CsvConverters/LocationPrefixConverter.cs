using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using System;
using System.Linq;

namespace Erx.Verification.Application.CsvConverters
{
    internal class LocationPrefixConverter : ITypeConverter
    {
        public object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
        {
            var segments = text
                .Split(" ", StringSplitOptions.TrimEntries)
                .Where(e => !string.IsNullOrWhiteSpace(e))
                .ToList();
            return !segments.Any() ? string.Empty : string.Join(' ', segments)
                .Trim()
                .Replace("จังหวัด", string.Empty)
                .Replace("แขวง", string.Empty)
                .Replace("เขต", string.Empty)
                .Replace("อำเภอ", string.Empty)
                .Replace("ตำบล", string.Empty);
        }

        public string ConvertToString(object value, IWriterRow row, MemberMapData memberMapData)
        {
            throw new NotImplementedException();
        }
    }
}
