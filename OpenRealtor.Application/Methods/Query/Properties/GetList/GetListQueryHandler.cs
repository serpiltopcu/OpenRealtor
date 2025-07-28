using MediatR;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Properties.GetList;

public class GetListQueryHandler(IOpenRealtorContext context, ITokenService tokenService)// : IRequestHandler<GetListQuery, DefaultResponse<GetListDto>>
{
    //public async Task<DefaultResponse<GetListDto>> Handle(GetListQuery request, CancellationToken cancellationToken)
    //{
    //    return await GetList(request, cancellationToken);
    //}

    //private async Task<DefaultResponse<GetListDto>> GetList(GetListQuery request, CancellationToken cancellationToken)
    //{
    //}
}