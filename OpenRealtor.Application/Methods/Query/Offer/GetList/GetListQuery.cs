using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.GetList;

public class GetListQuery : IRequest<DefaultResponse<List<GetListDto>>>
{
    public long OfferId { get; set; }
}