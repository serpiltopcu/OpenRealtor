using Azure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.Offer.GetList
{
    public class GetListQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetListQuery, DefaultResponse<List<GetListDto>>>
    {

        public async Task<DefaultResponse<List<GetListDto>>> Handle(GetListQuery request, CancellationToken cancellationToken)
        {
            return await GetList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetListDto>>> GetList(GetListQuery request, CancellationToken cancellationToken)
        {
            var userInfo = await context.Users.FirstAsync(a=>a.Id == currentUserService.GetUserId(), cancellationToken);

            var dto = await context.Offers
                .Include(a=>a.CoBuyer)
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
                    Id = EncryptDecryptHelper.Encrypt(a.Offers.FirstOrDefault().Id),
                    OfferValidityDate = b.OfferValidityDate.ConvertToSpecialFormat(),
                    PurchasePrice = b.PurchasePrice,
                    Status = b.IsDraft ? GetStatus(OfferStatusKeyModel.Draft) : GetStatus(b.StatusKey),
                    StatusKey = b.IsDraft ? OfferStatusKeyModel.Draft : b.StatusKey,
                    IsDraft = b.IsDraft,
                    StatusReason = b.StatusReason,
                    IsCoBuyer = b.CoBuyer!= null && b.CoBuyer.Email == userInfo.Email
                }).ToList()
            }).ToList();

            return DefaultResponse<List<GetListDto>>.Successful(model);
        }

        private string GetStatus(string key)
        {
            switch (key)
            {
                case OfferStatusKeyModel.Received:
                    return "Received";
                case OfferStatusKeyModel.Accepted:
                    return "Accepted";
                case OfferStatusKeyModel.Submitted:
                    return "Submitted";
                case OfferStatusKeyModel.Rejected:
                    return "Rejected";
                case OfferStatusKeyModel.CounterOffer:
                    return "Counter Offer";
                default:
                    return "Draft";
            }
        }
    }
}
