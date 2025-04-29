using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Property;
using OpenRealtor.Domain.Entities.Users;

namespace OpenRealtor.Domain.Entities.Offers;

public class Offer : BaseEntity
{
    public long? PropertyId { get; set; }
    [ForeignKey("PropertyId")]
    public Properties Property { get; set; }
    public long UserId { get; set; }
    [ForeignKey("UserId")]
    public User User { get; set; }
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

    public Offer()
    {
        Documents = new HashSet<OfferDocument>();
        Contingencies = new HashSet<OfferContingency>();
        CoBuyer = new CoBuyer();
        EscalationClause = new EscalationClause();
    }

    public CoBuyer CoBuyer { get; set; }
    public EscalationClause EscalationClause { get; set; }
    public ICollection<OfferDocument> Documents { get; set; }
    public ICollection<OfferContingency> Contingencies { get; set; }
}
