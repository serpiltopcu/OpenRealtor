using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenRealtor.Domain.Entities.Base;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class OfferContingency : BaseEntity
    {
        public long OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public string TypeKey { get; set; } 
        public bool IsSelect { get; set; }
        public string Address { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? DefectAllowance { get; set; }
        public bool? IsDefectAllowance { get; set; }

    }
}
