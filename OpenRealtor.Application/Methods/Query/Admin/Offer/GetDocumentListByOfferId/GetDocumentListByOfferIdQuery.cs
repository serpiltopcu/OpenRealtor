using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.Offer.GetDocumentListByOfferId
{
    public class GetDocumentListByOfferIdQuery:IRequest<DefaultResponse<List<GetDocumentListByOfferIdDto>>>
    {
        public long UserId { get; set; }
        public long OfferId { get; set; }
    }
}
