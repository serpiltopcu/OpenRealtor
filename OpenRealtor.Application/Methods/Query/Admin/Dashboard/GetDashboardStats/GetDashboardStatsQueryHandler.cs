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
                return DefaultResponse<GetDashboardStatsDto>.Failure("YouAreNotAdmin");

            var offers = context.Offers.AsQueryable();

            if (request.StartDate.HasValue)
                offers = offers.Where(o => o.CreatedDate >= request.StartDate.Value);

            if (request.EndDate.HasValue)
                offers = offers.Where(o => o.CreatedDate <= request.EndDate.Value);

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
                UserCount = context.Users.Count(),
                ReceivedOfferCount = offerCounts.Received,
                HomePreferenceCount = context.HomeSearchPreferences.Count(),
                AcceptedOfferCount = offerCounts.Accepted,
                SubmittedOfferCount = offerCounts.Submitted,
                RejectOfferCount = offerCounts.Rejected,
                TotalAcceptedOfferPrice = offerCounts.AcceptedTotalPrice,
            };

            return DefaultResponse<GetDashboardStatsDto>.Successful(dto);
        }
    }
}
