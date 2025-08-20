using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.HomePreference.GetHomePreferenceList
{
    public class GetHomePreferenceListDto
    {
        public long Id { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public string HomeTypes { get; set; }
        public string BuyingTimeframe { get; set; }
        public string WantToLiveIns { get; set; }
        public string BedroomCount { get; set; }
        public string BathroomCount { get; set; }
        public string MustToHaves { get; set; }
        public string NiceToHaves { get; set; }
        public string StatusKey { get; set; }
        public string Status { get; set; }
        public string CreatedDate { get; set; }
        public GetHomePreferenceUserInfoDto User { get; set; }

    }

    public class GetHomePreferenceUserInfoDto
    {
        public long? UserId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
