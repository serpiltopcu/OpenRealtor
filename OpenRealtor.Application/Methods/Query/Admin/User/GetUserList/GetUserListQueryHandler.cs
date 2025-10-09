using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Microsoft.IdentityModel.Tokens;

namespace OpenRealtor.Application.Methods.Query.Admin.User.GetUserList
{
    public class GetUserListQueryHandler(IOpenRealtorContext context, IAdminService adminService) : IRequestHandler<GetUserListQuery, DefaultResponse<List<GetUserListDto>>>
    {

        public async Task<DefaultResponse<List<GetUserListDto>>> Handle(GetUserListQuery request, CancellationToken cancellationToken)
        {
            return await GetUserList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetUserListDto>>> GetUserList(GetUserListQuery request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse<List<GetUserListDto>>.Failure("Admin:YouAreNotAdmin");

            var data = await context.Users
                .AsNoTracking()
                .Where(a=>(request.AllUsers ||  a.IsActive)
                &&(request.Keyword.IsNullOrEmpty() || (a.Email.Contains(request.Keyword) || (a.Name +" "+a.LastName).Contains(request.Keyword)
                || a.PhoneNumber.Contains(request.Keyword))))
                .OrderBy($"{request.Type} {request.Sort}")
                .Skip(request.Skip)
                .Take(request.Take)
                .ToListAsync(cancellationToken);

            var model = data.Select(b => new GetUserListDto()
            {
                CreatedDate = b.CreatedDate.ConvertToSpecialFormat(),
                Id = b.Id,
                Email = b.Email,
                IsActive = b.IsActive,
                IsMailVerification = b.IsEmailVerified,
                IsPhoneVerification = b.IsPhoneVerified,
                LastName = b.LastName,
                Name = b.Name,
                PhoneNumber = b.PhoneNumber,
            }).ToList();

            return DefaultResponse<List<GetUserListDto>>.Successful(model);
        }


    }
}