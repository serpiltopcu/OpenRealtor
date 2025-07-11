using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;

public class OfferContingencyLog : BaseLogEntity
{
    public long OfferContingencyId { get; set; }
    public long OfferId { get; set; }
    public string TypeKey { get; set; }
    public bool IsSelect { get; set; }
    public string Address { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public decimal? DefectAllowance { get; set; }
    public bool? IsDefectAllowance { get; set; }
    public string StatusKey { get; set; }

}
