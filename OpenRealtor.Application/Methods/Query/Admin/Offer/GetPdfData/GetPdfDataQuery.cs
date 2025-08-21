using MediatR;
using OpenRealtor.Application.Methods.Query.Offer.GetPdfDocumentByOfferId;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.Offer.GetPdfData
{
    public class GetPdfDataQuery : IRequest<DefaultResponse<GetPdfDataDto>>
    {
        public long OfferId { get; set; }
    }
}
