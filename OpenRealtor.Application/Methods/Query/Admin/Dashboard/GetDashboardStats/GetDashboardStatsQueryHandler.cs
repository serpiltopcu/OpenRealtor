using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;

namespace OpenRealtor.Application.Methods.Query.Admin.Dashboard.GetDashboardStats
{
    public class GetDashboardStatsQueryHAndler(IOpenRealtorContext context, IAdminService adminService) : IRequestHandler<GetDashboardStatsQuery, DefaultResponse<GetDashboardStatsDto>>
    {

        public async Task<DefaultResponse<GetDashboardStatsDto>> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
        {
            return await GetDashboardStats(request, cancellationToken);
        }

        private async Task<DefaultResponse<GetDashboardStatsDto>> GetDashboardStats(GetDashboardStatsQuery request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse<GetDashboardStatsDto>.Failure("Admin:YouAreNotAdmin");

            var offers = context.Offers.AsQueryable();

         
            if (request.StartDate.HasValue)
            {
                var start = DateTime.SpecifyKind(request.StartDate.Value.Date, DateTimeKind.Unspecified); 
                offers = offers.Where(o => o.CreatedDate >= start);
            }

            if (request.EndDate.HasValue)
            {
                var endExclusive = DateTime.SpecifyKind(
                    request.EndDate.Value.Date.AddDays(1),
                    DateTimeKind.Unspecified
                );
                offers = offers.Where(o => o.CreatedDate < endExclusive); 
            }


            var offerCounts = await offers
                   .GroupBy(o => 1)
       .Select(g => new
       {
           Received = g.Count(x => x.StatusKey == OfferStatusKeyModel.Received),
           Accepted = g.Count(x => x.StatusKey == OfferStatusKeyModel.Accepted),
           Submitted = g.Count(x => x.StatusKey == OfferStatusKeyModel.Submitted),
           Rejected = g.Count(x => x.StatusKey == OfferStatusKeyModel.Rejected),
           AcceptedTotalPrice = g.Where(x => x.StatusKey == OfferStatusKeyModel.Accepted)
                              .Sum(x => (decimal?)x.PurchasePrice) ?? 0m
       })
       .FirstOrDefaultAsync(cancellationToken);

            GetDashboardStatsDto dto = new ()
            {
                UserCount = context.Users.Where(a => a.IsActive).Count(),
                ReceivedOfferCount = offerCounts != null ? offerCounts.Received : 0,
                HomePreferenceCount = context.HomeSearchPreferences.Where(a=>a.IsActive).Count(),
                AcceptedOfferCount = offerCounts!= null ? offerCounts.Accepted : 0,
                SubmittedOfferCount = offerCounts != null ? offerCounts.Submitted : 0,
                RejectOfferCount = offerCounts != null ? offerCounts.Rejected : 0,
                TotalAcceptedOfferPrice = offerCounts != null ? offerCounts.AcceptedTotalPrice : 0,
            };

            return DefaultResponse<GetDashboardStatsDto>.Successful(dto);
        }
    }
}
