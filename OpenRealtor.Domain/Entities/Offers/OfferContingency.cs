using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class OfferContingency : BaseEntityOnlyDml
    {
        public long OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public string ContingencyTypeKey { get; set; }
    }
}
