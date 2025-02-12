using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.PropertyLogs;

public class TourRequestLog : BaseLogEntityOnlyDml
{
    public long PropertyId { get; set; }
    public long UserId { get; set; }
    public DateTime RequestDate { get; set; }
    public string StatusKey { get; set; }
    public string Note { get; set; }
}
