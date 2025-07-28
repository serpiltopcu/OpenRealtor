using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.HomePreference.GetList;

public class GetListQuery : IRequest<DefaultResponse<List<GetListDto>>>
{
    public int Skip { get; set; }
    public int Take { get; set; } = 10;
    public string Search { get; set; }
}