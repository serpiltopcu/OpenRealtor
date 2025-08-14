using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.HomePreference.GetDetail
{
    public class GetDetailDto
    {
        public string Id { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public string[] HomeTypes { get; set; }
        public string BuyingTimeframe { get; set; }
        public string[] WantToLiveIns { get; set; }
        public string BedroomCount { get; set; }
        public string BathroomCount { get; set; }
        public string[] MustToHaves { get; set; }
        public string[] NiceToHaves { get; set; }
        public string[] OptionMustToHaves { get; set; }
        public string[] OptionNiceToHaves { get; set; }
        public string StatusKey { get; set; }
        public string Status { get; set; }
    }
}
