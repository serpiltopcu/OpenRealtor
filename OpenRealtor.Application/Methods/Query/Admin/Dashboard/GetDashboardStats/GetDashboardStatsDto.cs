using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.Dashboard.GetDashboardStats
{
    public class GetDashboardStatsDto
    {
        public int UserCount { get; set; }
        public int ReceivedOfferCount { get; set; }
        public int SubmittedOfferCount { get; set; }
        public int AcceptedOfferCount { get; set; }
        public int RejectOfferCount { get; set; }
        public int HomePreferenceCount { get; set; }
        public decimal TotalAcceptedOfferPrice { get; set; }
    }
}
