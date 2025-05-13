using OpenRealtor.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Form
{
   public class HomeSearchPreference : BaseEntity
    {
        public decimal PriceMin { get; set; }
        public decimal PriceMax { get; set; }
        public bool HomeTypeSingle { get; set; }
        public bool HomeTypeCombo { get; set; }
        public bool HomeTypeMulti { get; set; }
        public string BuyingTimelineKey { get; set; }  
        public string PreferredCities { get; set; }
        public string BedroomCount { get; set; }
        public string MustHaves { get; set; }   
        public string NiceToHaves { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ReferralSourceKey { get; set; }
    }


}
