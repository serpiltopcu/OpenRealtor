using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Methods.Query.Offer.CheckHasOfferPreparation;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Offer.CheckHasOfferPreparation;

internal class CheckHasOfferPreparationQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<CheckHasOfferPreparationQuery, DefaultResponse<CheckHasOfferPreparationDto>>
{
    public async Task<DefaultResponse<CheckHasOfferPreparationDto>> Handle(CheckHasOfferPreparationQuery request, CancellationToken cancellationToken)
    {
        return await CheckHasOfferPreparationHandle(request, cancellationToken);
    }

    private async Task<DefaultResponse<CheckHasOfferPreparationDto>> CheckHasOfferPreparationHandle(CheckHasOfferPreparationQuery request, CancellationToken cancellationToken)
    {
        var checkPreparation = context.OfferPreparationStatuses.Any(a => a.UserId == currentUserService.GetUserId());

        var drafts = await context.Offers.OrderByDescending(a => a.CreatedDate).Where(a => a.CreatedByUserId == currentUserService.GetUserId() && a.IsDraft).ToListAsync( cancellationToken);
        
        return DefaultResponse<CheckHasOfferPreparationDto>.Successful(new CheckHasOfferPreparationDto()
        {
            Drafts = drafts.Select(a=>new DraftInfoDto()
            {
                 Address = a.PropertyAddress,
                  DraftId = EncryptDecryptHelper.Encrypt(a.Id),
                  CreatedDate = a.DmlDate ?? a.CreatedDate
            }).ToList(),
            HasPreparation = checkPreparation
        });
    }
}