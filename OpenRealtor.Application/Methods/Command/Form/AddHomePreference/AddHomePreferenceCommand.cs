using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Form.AddHomePreference
{
   public class AddHomePreferenceCommand:IRequest<DefaultResponse>
    {
        public decimal PriceMin { get; set; }
        public decimal PriceMax { get; set; }
        public bool HomeTypeSingle { get; set; }
        public bool HomeTypeCombo { get; set; }
        public bool HomeTypeMulti { get; set; }
        public string BuyingTimelineKey { get; set; }  
        public string WantToLiveIn { get; set; } 
        public string BedroomCount { get; set; }
        public string MustHaves { get; set; }       
        public string NiceToHaves { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ReferralSourceKey { get; set; }
    }
}
