using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.PropertyLogs
{
    public class PropertyFeatureLog : BaseLogEntity
    {
        public long PropertyId { get; set; }
        public string ParameterKey { get; set; }
        public string ParameterValue { get; set; }
    }
}
