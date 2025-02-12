using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;

public class OfferContingencyLog : BaseLogEntityOnlyDml
{
    public long OfferId { get; set; }
    public string ContingencyTypeKey { get; set; }
}
