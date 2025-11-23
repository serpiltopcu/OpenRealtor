using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.Offer.CheckFirstOffer
{
    public class CheckFirstOfferQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<CheckFirstOfferQuery, DefaultResponse<bool>>
    {
        public async Task<DefaultResponse<bool>> Handle(CheckFirstOfferQuery request, CancellationToken cancellationToken)
        {
            return await CheckFirstOffer(request, cancellationToken);
        }

        private async Task<DefaultResponse<bool>> CheckFirstOffer(CheckFirstOfferQuery request, CancellationToken cancellationToken)
        {

            var checkOffer = await context.Offers.AnyAsync(a=>a.CreatedByUserId == currentUserService.GetUserId() && a.StatusKey != OfferStatusKeyModel.Draft && a.IsActive, cancellationToken: cancellationToken);

            return DefaultResponse<bool>.Successful(!checkOffer);
        }
    }
}
