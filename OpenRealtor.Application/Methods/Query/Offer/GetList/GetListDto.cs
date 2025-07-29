using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.GetList
{
    public class GetListDto 
    {
        public string PropertyAddress { get; set; }

        public List<GetListInfoDto> List { get; set; }
    }

    public class GetListInfoDto
    {

        public string Id { get; set; }
        public decimal? PurchasePrice { get; set; }
        public string OfferValidityDate { get; set; }
        public string CreatedDate { get; set; }
        public string StatusKey { get; set; }
        public string Status { get; set; }
        public string StatusReason { get; set; }
        public bool IsDraft { get; set; }
        public bool IsCoBuyer { get; set; }

    }
}
