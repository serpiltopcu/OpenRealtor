using MediatR;
using Shared.Dto;

namespace OpenRealtor.Application.Methods.Command.HomePreference.AddHomePreference
{
   public class AddHomePreferenceCommand:IRequest<DefaultResponse>
    {
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public string[] HomeTypeKeys { get; set; }
        public string BuyingTimeframeKey { get; set; }  
        public string[] WantToLiveInKeys { get; set; } 
        public string BedroomCountKey { get; set; }
        public string BathroomCountKey { get; set; }
        public string[] MustToHaveKeys { get; set; }       
        public string[] NewMustOptions{ get; set; }       
        public string[] NiceToHaveKeys { get; set; }
        public string[] NewNiceOptions { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string ReferralSourceKey { get; set; }
        public string ReferralSourceOther { get; set; }
        public bool IsProvidedRegister { get; set; }
    }
}
