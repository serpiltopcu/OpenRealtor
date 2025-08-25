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
        public static DateTime? ConvertStringToDatetime(this string input) =>
            DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None,out DateTime dt) ? dt : null;
    }
}
