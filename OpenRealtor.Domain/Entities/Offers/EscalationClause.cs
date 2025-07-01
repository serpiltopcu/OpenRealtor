using OpenRealtor.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class EscalationClause : BaseEntity
    {
        public long OfferId { get; set; }
        public Offer Offer { get; set; }
        public decimal MaximumOfferPrice { get; set; }
        public decimal IncrementAmount { get; set; }
    }
}
