using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Helper
{
    public static class DateTimeExtensions
    {
        /// <summary>
        /// "dd MMM, yyyy"
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string ConvertToSpecialFormat(this DateTime? date)
        {
            if(date == null) return null;
            return date.Value.ToString("dd MMM, yyyy", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// "dd MMM, yyyy"
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string ConvertToSpecialFormat(this DateTime date)
        {
            return date.ToString("dd MMM, yyyy", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// "M/d/yyyy h:mm tt"
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string ConvertToDateTimeFormat(this DateTime date)
        {
            return date.ToString("M/d/yyyy h:mm tt", CultureInfo.InvariantCulture);
        }

        static string[] formats = { "M/d/yyyy", "MM/dd/yyyy",  "yyyy-MM-ddTHH:mm:ss.fffZ","yyyy-MM-ddTHH:mm:ssZ","yyyy-MM-ddTHH:mm:ss" };

        /// <summary>
        ///  "M/d/yyyy", "MM/dd/yyyy" 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static DateTime? ConvertStringToDatetime(this string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            // 'o' → ISO 8601 round-trip (Z/+03:00 vs.), 0–7 kesir hanesi
            if (DateTimeOffset.TryParseExact(
                    input,
                    new[] { "o", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out var dto))
            {
                return dto.DateTime; 
            }

            // Tarih-only fallback’lar
            if (DateTime.TryParseExact(
                    input,
                    new[] { "M/d/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeLocal,
                    out var d))
            {
                return d;
            }

            return null;
        }

        public static DateOnly? ConvertStringToDateOnly(this string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            if (DateTimeOffset.TryParseExact(
                input,
                new[] { "o", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK" },
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out var dto))
            {
                return DateOnly.FromDateTime(dto.Date);
            }
            if (DateTime.TryParseExact(
                input,
                new[] { "M/d/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" },
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeLocal,
                out var d))
            {
                return DateOnly.FromDateTime(d);
            }

            return null;
        }

        public static DateTime ToDateTimeOffset(this DateOnly dateOnly)
        {
            var dateTime = dateOnly.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);

            return dateTime;
        }

    }
}
