using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.PropertyLogs
{
    public class AgentLog : BaseLogEntity
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string OfficeName { get; set; }
        public string MlsId { get; set; }
    }
}
