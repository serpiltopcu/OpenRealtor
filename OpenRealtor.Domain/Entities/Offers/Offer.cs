using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.General;
using OpenRealtor.Domain.Entities.Logs.OfferLogs;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Entities.Offers;

public class Offer : BaseEntity
{
    public long? PropertyId { get; set; }
    [ForeignKey("PropertyId")]
    public Properties Property { get; set; }
    public string PropertyAddress { get; set; }
    public string PropertyUsingTypeKey { get; set; }
    public decimal? PurchasePrice { get; set; }
    public DateTime? OfferValidityDate { get; set; }
    public string OfferValidityTime { get; set; }
    public string PayOptionTypeKey { get; set; }
    public string DownPaymentTypeKey { get; set; }
    public int? DownPayment { get; set; }
    public decimal? InitialDeposit { get; set; }
    public decimal? AdditionalDeposit { get; set; }
    public DateTime? PSSignDate { get; set; }
    public DateTime? ClosingDate { get; set; }
    public string ClosingTime { get; set; }
    public string StatusKey { get; set; }
    public bool IsDraft { get; set; }
    public int CurrentStep { get; set; }
    public string StatusReason { get; set; }
    public string BuyerCommissionRate { get; set; }

    public Offer()
    {
        Documents = new HashSet<OfferDocument>();
        Contingencies = new HashSet<OfferContingency>();
    }

    public virtual CoBuyer CoBuyer { get; set; }
    public virtual Buyer Buyer { get; set; }
    public virtual EscalationClause EscalationClause { get; set; }
    public ICollection<OfferDocument> Documents { get; set; }
    public ICollection<OfferContingency> Contingencies { get; set; }
    public virtual ReferralSource ReferralSource { get; set; }

    public static OfferLog AddLog(Offer arg) => new ()
    {
        AdditionalDeposit = arg.AdditionalDeposit,
        ClosingDate = arg.ClosingDate,
        ClosingTime = arg.ClosingTime,
        CreatedByUserId = arg.CreatedByUserId,
        CreatedDate = arg.CreatedDate,
        DmlDate = arg.DmlDate,
        DmlType = arg.DmlType,
        DmlUserId = arg.DmlUserId,
        DownPayment = arg.DownPayment,
        DownPaymentTypeKey = arg.DownPaymentTypeKey,
        InitialDeposit = arg.InitialDeposit,
        IsActive = arg.IsActive,
        OfferId = arg.Id,
        OfferValidityDate = arg.OfferValidityDate,
        OfferValidityTime = arg.OfferValidityTime,
        PayOptionTypeKey = arg.PayOptionTypeKey,
        PropertyAddress = arg.PropertyAddress,
        PropertyId = arg.PropertyId,
        PropertyUsingTypeKey = arg.PropertyUsingTypeKey,
        PSSignDate = arg.PSSignDate,
        PurchasePrice = arg.PurchasePrice,
        StatusKey = arg.StatusKey,
        LogDate = DateTime.UtcNow,
        BuyerCommissionRate = arg.BuyerCommissionRate,
    };
}
