using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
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

            var dto = context.Offers.Where(a => a.CreatedByUserId == currentUserService.GetUserId());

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
                CreatedDate = a.Offers.FirstOrDefault().CreatedDate,
                Id = a.Offers.FirstOrDefault().Id,
                OfferValidityDate = a.Offers.FirstOrDefault().OfferValidityDate,
                PurchasePrice = a.Offers.FirstOrDefault().PurchasePrice,
                PropertyAddress = a.PropertyAddress,
                Status = a.Offers.FirstOrDefault().StatusKey.ToString(),
                List = a.Offers.Select(b => new GetListInfoDto()
                {
                    CreatedDate = b.CreatedDate,
                    Id = b.Id,
                    OfferValidityDate = b.OfferValidityDate,
                    PurchasePrice = b.PurchasePrice,
                    Status = b.StatusKey.ToString(),
                }).ToList()
            }).ToList();

            return DefaultResponse<List<GetListDto>>.Successful(model);

        }
    }
}
