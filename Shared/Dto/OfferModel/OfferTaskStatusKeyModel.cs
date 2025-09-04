using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.OfferModel
{
    public static class OfferTaskStatusKeyModel
    {
        public const string NotStarted = "NS";
        public const string InProgress = "IP";
        public const string Done = "D";
        public const string Blocked = "B";
        public const string Missed = "M";

        public static string GetStatusName(string code)
        {
            return code switch
            {
                "NS" => "Not Started",
                "IP" => "In Progress",
                "D" => "Done",
                "B" => "Blocked",
                "M" => "Missed",
                _ => "Unknown"
            };
        }
    }
}
