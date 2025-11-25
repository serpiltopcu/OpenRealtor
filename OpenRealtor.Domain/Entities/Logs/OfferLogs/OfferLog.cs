using OpenRealtor.Domain.Entities.Logs.BaseLog;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;

public class OfferLog : BaseLogEntity
{
    public long? OfferId { get; set; }
    public long? PropertyId { get; set; }
    public string PropertyAddress { get; set; }
    public string PropertyUsingTypeKey { get; set; }
    public decimal? PurchasePrice { get; set; }
    public DateOnly? OfferValidityDate { get; set; }
    public string OfferValidityTime { get; set; }
    public string PayOptionTypeKey { get; set; }
    public string DownPaymentTypeKey { get; set; }
    public int? DownPayment { get; set; }
    public decimal? InitialDeposit { get; set; }
    public decimal? AdditionalDeposit { get; set; }
    public DateOnly? PSSignDate { get; set; }
    public DateOnly? ClosingDate { get; set; }
    public string ClosingTime { get; set; }
    public string StatusKey { get; set; }
    public bool IsDraft { get; set; }
    public int CurrentStep { get; set; }
    public string StatusReason { get; set; }
    public string BuyerCommissionRate { get; set; }
    public DateTime? AcceptedDate { get; set; }
}
