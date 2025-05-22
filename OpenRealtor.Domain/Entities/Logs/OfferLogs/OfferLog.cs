using OpenRealtor.Domain.Entities.Logs.BaseLog;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenRealtor.Domain.Entities.Logs.OfferLogs;

public class OfferLog : BaseLogEntity
{
    public long? OfferId { get; set; }
    public long? PropertyId { get; set; }
    public long UserId { get; set; }
    public string PropertyAddress { get; set; }
    public string PropertyUsingType { get; set; }
    public decimal PurchasePrice { get; set; }
    public DateTime OfferValidityDate { get; set; }
    public bool UseLoan { get; set; }
    public string DownPaymentTypeKey { get; set; }
    public int DownPayment { get; set; }
    public decimal InitialDeposit { get; set; }
    public decimal AdditionalDeposit { get; set; }
    public DateTime PSSignDate { get; set; }
    public DateTime ClosingDate { get; set; }
    public string StatusKey { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public bool WillBuyWithSomeoneElse { get; set; }

}
