using MediatR;
using OpenRealtor.Application.Methods.Query.Offer.GetDetail;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.GetDetail
{
    public class GetDetailQuery : IRequest<DefaultResponse<GetDetailDto>>
    {
        public string Id { get; set; }
    }
}
