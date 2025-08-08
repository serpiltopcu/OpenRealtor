using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.Offer.GetOfferList
{
    public class GetOfferListQuery:IRequest<DefaultResponse<List<GetOfferListDto>>>
    {
        public string Keyword { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public string Sort { get; set; }
        public string Type { get; set; }
        public string StatusKey { get; set; }
    }
}
