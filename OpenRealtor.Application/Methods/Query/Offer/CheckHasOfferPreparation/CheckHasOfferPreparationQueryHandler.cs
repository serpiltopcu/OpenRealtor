using MediatR;
using OpenRealtor.Application.Methods.Query.Offer.CheckHasOfferPreparation;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.CheckHasOfferPreparation;

internal class CheckHasOfferPreparationQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<CheckHasOfferPreparationQuery, DefaultResponse<bool>>
{
    public async Task<DefaultResponse<bool>> Handle(CheckHasOfferPreparationQuery request, CancellationToken cancellationToken)
    {
        return await CheckHasOfferPreparationHandle(request, cancellationToken);
    }

    private async Task<DefaultResponse<bool>> CheckHasOfferPreparationHandle(CheckHasOfferPreparationQuery request, CancellationToken cancellationToken)
    {
        return DefaultResponse<bool>.Successful(context.OfferPreparationStatuses.Any(a => a.UserId == currentUserService.GetUserId()));
    }
}