using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;

public class OfferContingencyLog : BaseLogEntity
{
    public long OfferContingencyId { get; set; }
    public long OfferId { get; set; }
    public string TypeKey { get; set; }
    public bool IsSelect { get; set; }

}
