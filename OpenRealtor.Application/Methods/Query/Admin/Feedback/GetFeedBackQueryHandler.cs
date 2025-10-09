using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Common.Services;
using OpenRealtor.Application.Methods.Query.Admin.Offer.GetOfferList;
using OpenRealtor.Application.Methods.Query.Admin.ReferAFriend;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.Feedback
{
    internal class GetFeedBackQueryHandler(IOpenRealtorContext context, IAdminService adminService) : IRequestHandler<GetFeedBackQuery, DefaultResponse<List<GetFeedBackDto>>>
    {
        public async Task<DefaultResponse<List<GetFeedBackDto>>> Handle(GetFeedBackQuery request, CancellationToken cancellationToken)
        {
            return await GetFeedBackList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetFeedBackDto>>> GetFeedBackList(GetFeedBackQuery request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse<List<GetFeedBackDto>>.Failure("Admin:YouAreNotAdmin");

            var list = await context.FeedBacks.AsNoTracking()
                .Select(a => new GetFeedBackDto()
                {
                    Id = a.Id,
                    Message = a.Comment,
                    UserId = a.UserId,
                    Rate = a.Rating,
                    CreatedDate = a.CreatedDate,
                }).ToListAsync(cancellationToken);

            if(list.Count == 0)
                return DefaultResponse<List<GetFeedBackDto>>.Successful(list);

            var userIds = list.Select(a => a.UserId).ToList();
            var user = await context.Users.Where(a => userIds.Any(b => b == a.Id)).Select(a => new {a.Id, a.Name, a.LastName}).ToListAsync(cancellationToken) ;

            list.ForEach(a =>
            {
                var u = user.FirstOrDefault(b => b.Id == a.UserId);
                if (u != null)
                {
                    a.Name = u.Name + " " + u.LastName;
                }
            });

            return DefaultResponse<List<GetFeedBackDto>>.Successful(list);
        }
    }
}
