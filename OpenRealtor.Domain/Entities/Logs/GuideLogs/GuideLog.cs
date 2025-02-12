using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.GuideLogs;

public class GuideLog : BaseLogEntityOnlyDml
{
    public string Title { get; set; }
    public string Description { get; set; }
    public short Order { get; set; }

}
