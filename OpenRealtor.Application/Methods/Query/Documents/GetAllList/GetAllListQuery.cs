using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Documents.GetAllList;

public class GetAllListQuery:IRequest<DefaultResponseWithTotalCount<List<GetAllListDto>>>
{
    public string Type { get; set; }
    public int? Skip { get; set; }
    public int? Take { get; set; }
}
