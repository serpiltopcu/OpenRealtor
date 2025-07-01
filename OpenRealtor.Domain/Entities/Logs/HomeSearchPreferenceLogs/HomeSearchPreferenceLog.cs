using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.HomeSearchPreferenceLogs
{
    public class HomeSearchPreferenceLog : BaseLogEntity
    {
        public long HomeSearchPreferenceId { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public string HomeTypeKeys { get; set; }
        public string BuyingTimeframeKey { get; set; }
        public string WantToLiveInKeys { get; set; }
        public string BedroomCountKey { get; set; }
        public string BathroomCountKey { get; set; }
        public string MustToHaveKeys { get; set; }
        public string NewMustOptions { get; set; }
        public string NiceToHaveKeys { get; set; }
        public string NewNiceOptions { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsProvidedRegister { get; set; }
        public string StatusKey { get; set; }
    }

}
