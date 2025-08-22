using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.HomeSearchPreferences;
using OpenRealtor.Domain.Entities.Offers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.General
{
    public class ReferralSource:BaseEntity
    {
        public long? OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public long? HomeSearchPreferenceId { get; set; }
        [ForeignKey("HomeSearchPreferenceId")]
        public HomeSearchPreference HomeSearchPreference { get; set; }
        public string SourceKey { get; set; }
        public string OtherText { get; set; }
    }
}
