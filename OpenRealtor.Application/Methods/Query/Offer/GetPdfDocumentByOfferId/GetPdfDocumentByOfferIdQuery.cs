using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.GetPdfDocumentByOfferId
{
    public class GetPdfDocumentByOfferIdQuery :IRequest<DefaultResponse<GetPdfDocumentByOfferIdDto>>
    {
        public string OfferId { get; set; }
    }
}
