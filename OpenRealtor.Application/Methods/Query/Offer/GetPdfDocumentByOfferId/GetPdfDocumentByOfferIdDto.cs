using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.GetPdfDocumentByOfferId
{
    public class GetPdfDocumentByOfferIdDto
    {
        public byte[] File { get; set; }
        public byte[] MAFile { get; set; }
        public bool IsFirstOffer { get; set; }
    }
}
