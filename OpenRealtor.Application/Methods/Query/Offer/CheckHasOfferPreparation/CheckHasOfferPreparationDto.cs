using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.CheckHasOfferPreparation
{
    public class CheckHasOfferPreparationDto
    {
        public bool HasPreparation { get; set; }
        public List<DraftInfoDto> Drafts { get; set; }
    }
    public class DraftInfoDto
    {
        public string DraftId { get; set; }
        public string Address { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
