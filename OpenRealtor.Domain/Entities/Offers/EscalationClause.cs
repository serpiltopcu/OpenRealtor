using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Offers
{
    public class EscalationClause
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long OfferId { get; set; }
        public Offer Offer { get; set; }
        public decimal MaximumOfferPrice { get; set; }
        public decimal IncrementAmount { get; set; }
        public bool IsActive { get; set; }
    }
}
