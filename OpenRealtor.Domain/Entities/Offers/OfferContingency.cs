using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Property;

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
