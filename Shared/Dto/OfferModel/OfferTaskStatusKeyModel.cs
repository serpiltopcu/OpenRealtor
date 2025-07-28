using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto.OfferModel
{
    public static class OfferTaskStatusKeyModel
    {
        public const string Pending = "P";
        public const string InProgress = "IP";
        public const string OnHold = "OH";
        public const string Completed = "CMP";
        public const string Cancelled = "CNC";

        public static string GetStatusName(string code)
        {
            return code switch
            {
                "P" => "Pending",
                "IP" => "In Progress",
                "OH" => "On Hold",
                "CMD" => "Completed",
                "CND" => "Cancelled",
                _ => "Unknown"
            };
        }
    }
}
