using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;

public class OfferContingencyDetailLog : BaseLogEntity
{
    public long OfferContingencyDetailId { get; set; }
    public string ParameterTypeKey { get; set; }
    public string ParameterValue { get; set; }
    public string StatusKey { get; set; }
    public DateTime? ActionDate { get; set; }

}
