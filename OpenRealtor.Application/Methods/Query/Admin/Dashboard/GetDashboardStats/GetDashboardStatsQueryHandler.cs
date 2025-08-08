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

            var offerCounts = await context.Offers
       .GroupBy(o => 1)
       .Select(g => new
       {
           Accepted = g.Count(x => x.StatusKey == OfferStatusKeyModel.Accepted),
           Submitted = g.Count(x => x.StatusKey == OfferStatusKeyModel.Submitted),
           Rejected = g.Count(x => x.StatusKey == OfferStatusKeyModel.Rejected)
       })
       .FirstOrDefaultAsync();

            GetDashboardStatsDto dto = new GetDashboardStatsDto()
            {
                UserCount = context.Users.Count(),
                HomePreferenceCount = context.HomeSearchPreferences.Count(),
                AcceptedOfferCount = offerCounts.Accepted,
                SubmittedOfferCount = offerCounts.Submitted,
                RejectOfferCount = offerCounts.Rejected,
            };

            return DefaultResponse<GetDashboardStatsDto>.Successful(dto);
        }
    }
}
