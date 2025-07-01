using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.Offers
{
  public  class OfferDocument : BaseEntity
    {
        public long OfferId { get; set; }
        [ForeignKey("OfferId")]
        public Offer Offer { get; set; }
        public long DocumentId { get; set; }
        [ForeignKey("DocumentId")]
        public UserDocument Document { get; set; }
        public string TypeKey { get; set; }
    }
}
