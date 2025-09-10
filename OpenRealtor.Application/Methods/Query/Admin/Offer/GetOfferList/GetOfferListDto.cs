using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.Offer.GetOfferList
{
    public class GetOfferListDto
    {
        public long Id { get; set; }
        public string IdStr { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; }
        public decimal? PurchasePrice { get; set; }
        public string OfferValidityDate { get; set; }
        public string CreatedDate { get; set; }
        public string StatusKey { get; set; }
        public string Status { get; set; }
        public string StatusReason { get; set; }
        public bool HasCoBuyer { get; set; }
        public string PropertyAddress { get; set; }
    }
}
