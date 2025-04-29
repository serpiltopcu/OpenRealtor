using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.GetList
{
    public class GetListDto : GetListInfoDto
    {        public string PropertyAddress { get; set; }
        public List<GetListInfoDto> List { get;set; }
    }

    public class GetListInfoDto
    {

        public long Id { get; set; }

        public decimal PurchasePrice { get; set; }
        public DateTime OfferValidityDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }

    }
}
