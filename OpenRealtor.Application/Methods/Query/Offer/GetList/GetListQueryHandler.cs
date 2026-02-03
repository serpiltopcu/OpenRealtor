using Azure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.Offer.GetList
{
    public class GetListQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IOfferService offerService) : IRequestHandler<GetListQuery, DefaultResponse<List<GetListDto>>>
    {

        public async Task<DefaultResponse<List<GetListDto>>> Handle(GetListQuery request, CancellationToken cancellationToken)
        {
            return await GetList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetListDto>>> GetList(GetListQuery request, CancellationToken cancellationToken)
        {
            var userInfo = await context.Users.FirstAsync(a => a.Id == currentUserService.GetUserId(), cancellationToken);

            var dto = await context.Offers
                .Include(a => a.CoBuyer)
                .AsNoTracking()
                .Where(a => a.CreatedByUserId == currentUserService.GetUserId() || (a.CoBuyer != null && a.CoBuyer.Email == userInfo.Email)).ToListAsync(cancellationToken);

            var groupList = dto.GroupBy(
                   a => a.PropertyAddress,
                   a => a,
                   (key, list) => new
                   {
                       PropertyAddress = key,
                       Offers = list.OrderByDescending(a => a.Id).ToList(),
                   }).ToList();

            var model = groupList.Select(a => new GetListDto()
            {
                PropertyAddress = a.PropertyAddress,
                List = a.Offers.Select(b => new GetListInfoDto()
                {
                    CreatedDate = b.CreatedDate.ConvertToSpecialFormat(),
                    Id = EncryptDecryptHelper.Encrypt(b.Id),
                    OfferValidityDate = b.OfferValidityDate.HasValue ? b.OfferValidityDate.Value.ToDateTimeOffset().ConvertToSpecialFormat() : null,
                    PurchasePrice = b.PurchasePrice,
                    Status = offerService.GetStatus(b.StatusKey),
                    StatusKey = b.StatusKey,
                    IsDraft = b.IsDraft,
                    StatusReason = b.StatusReason,
                    IsCoBuyer = b.CoBuyer != null && b.CoBuyer.Email == userInfo.Email
                }).ToList()
            }).ToList();

            return DefaultResponse<List<GetListDto>>.Successful(model);
        }


    }
}
