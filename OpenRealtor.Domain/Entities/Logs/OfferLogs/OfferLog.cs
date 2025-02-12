using OpenRealtor.Domain.Entities.Logs.BaseLog;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;

public class OfferLog : BaseLogEntity
{
    public long PropertyId { get; set; }
    public long UserId { get; set; }
    public decimal OfferAmount { get; set; }
    public decimal InitialDeposit { get; set; }
    public string StatusKey { get; set; }
    public DateTime? ClosingDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string DownPaymentTypeKey { get; set; }
    public string DownPayment { get; set; }


}
