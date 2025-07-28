using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Documents.GetList;

public class GetListQuery:IRequest<DefaultResponse<List<GetListDto>>>
{
    public string Type { get; set; }
}
