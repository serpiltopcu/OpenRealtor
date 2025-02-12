using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.GuideLogs
{
    public class GuideDetailLog : BaseLogEntityOnlyDml
    {
        public long GuideId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public short Order { get; set; }
        public string Icon { get; set; }
    }
}
