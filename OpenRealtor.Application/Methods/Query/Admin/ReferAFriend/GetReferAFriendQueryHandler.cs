using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Common.Services;
using OpenRealtor.Application.Methods.Query.Admin.Offer.GetOfferList;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.DefinitionModels;
using Shared.Dto.UsertModels;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.ReferAFriend
{
    public class GetReferAFriendQueryHandler(IOpenRealtorContext context,  IAdminService adminService) : IRequestHandler<GetReferAFriendQuery, DefaultResponse<List<GetReferAFriendDto>>>
    {
        public async Task<DefaultResponse<List<GetReferAFriendDto>>> Handle(GetReferAFriendQuery request, CancellationToken cancellationToken)
        {
            return await GetReferAFriendList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetReferAFriendDto>>> GetReferAFriendList(GetReferAFriendQuery request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse<List<GetReferAFriendDto>>.Failure("Admin:YouAreNotAdmin");

            var list = await context.ReferAFriends.AsNoTracking()
                .Select(a => new GetReferAFriendDto()
                {
                    Id = a.Id,
                    StatusKey = a.StatusKey,
                    TheirEmail = a.TheirEmail,
                    TheirName = a.TheirName,
                    YourEmail = a.YourEmail,
                    YourName = a.YourName,
                    CreatedDate = a.CreatedDate
                }).ToListAsync(cancellationToken);

            return DefaultResponse<List<GetReferAFriendDto>>.Successful(list);
        }
    }
}
