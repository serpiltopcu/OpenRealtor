using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.FormLogs
{
    public class HomeSearchPreferenceLog : BaseLogEntity
    {
        public long HomeSearchPreferenceId { get; set; }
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
