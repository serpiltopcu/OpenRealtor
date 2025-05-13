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
        public static string ConvertToSpecialFormat(this DateTime date)
        {
            return date.ToString("dd MMM, yyyy", CultureInfo.InvariantCulture);
        }
    }
}
