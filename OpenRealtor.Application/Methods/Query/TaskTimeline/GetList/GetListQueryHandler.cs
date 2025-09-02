using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.TaskTimeline.GetList
{
    public class GetListQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetListQuery, DefaultResponse<List<GetListDto>>>
    {
        public async Task<DefaultResponse<List<GetListDto>>> Handle(GetListQuery request, CancellationToken cancellationToken)
        {
            return await GetList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetListDto>>> GetList(GetListQuery request, CancellationToken cancellationToken)
        {

            var userData = await context.Users.FirstOrDefaultAsync(a => a.Id == currentUserService.GetUserId(), cancellationToken);

            var dto = await context.OfferContingencies
                .Include(a => a.Offer)
                .AsNoTracking()
                .Where(a =>( a.IsSelect && a.Offer.CreatedByUserId == currentUserService.GetUserId()  || (a.Offer.CoBuyer != null && a.Offer.CoBuyer.Email == userData.Email))&& (a.Offer.StatusKey == OfferStatusKeyModel.Accepted  ||  a.Offer.StatusKey == OfferStatusKeyModel.Submitted))
                .ToListAsync(cancellationToken);

            var groupList = dto.GroupBy(
                 a => a.OfferId,
                 a => a,
                 (key, list) => new
                 {
                     OfferId = key,
                     Contingencies = list
                .OrderByDescending(a => a.Id)
                .Select(c => new
                {
                    c.Id,
                    c.TypeKey,
                    c.OfferId,
                    c.ToDate,
                    c.Offer,
                    c.StatusKey
                })
                .ToList()
                 }).ToList();

            var model = groupList.Select(a => new GetListDto()
            {
                Address = a.Contingencies.First().Offer.PropertyAddress,
                OfferId = EncryptDecryptHelper.Encrypt(a.OfferId),
                List = a.Contingencies.Where(x => x.ToDate != null).Select(x => new GetListInfoDto()
                {
                    Id = EncryptDecryptHelper.Encrypt(x.Id),
                    DueDate = x.ToDate.Value,
                    TypeKey = x.TypeKey,
                    Type = x.TypeKey,
                    OfDays = GetOfDays(x.ToDate.Value),
                    StatusKey = x.StatusKey,
                    Status = OfferTaskStatusKeyModel.GetStatusName(x.StatusKey)
                }).ToList()

            }).ToList();

            return DefaultResponse<List<GetListDto>>.Successful(model);
        }

        private string GetOfDays(DateTime dueDate)
        {
            if (dueDate.Date < DateTime.Now.Date)
                return "Past";
            else if (dueDate.Date == DateTime.Now.Date)
                return "Last day";
            else
            {
                var days = (dueDate.Date - DateTime.Now.Date).Days;
                if (days == 1) return $"{days} day left";
                else return $"{days} days left";
            }
        }
    }
}
