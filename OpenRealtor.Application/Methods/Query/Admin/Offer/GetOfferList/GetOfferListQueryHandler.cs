using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.Offer.GetOfferList
{
    public class GetOfferListQueryHandler(IOpenRealtorContext context, IAdminService adminService) : IRequestHandler<GetOfferListQuery, DefaultResponse<List<GetOfferListDto>>>
    {

        public async Task<DefaultResponse<List<GetOfferListDto>>> Handle(GetOfferListQuery request, CancellationToken cancellationToken)
        {
            return await GetOfferList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetOfferListDto>>> GetOfferList(GetOfferListQuery request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse<List<GetOfferListDto>>.Failure("YouAreNotAdmin");

            var data = await context.Offers
                .Include(a=>a.Buyer)
                .Include(a => a.CoBuyer)
                .AsNoTracking()
                .Where(a => a.IsActive && !a.IsDraft && (request.StatusKey.IsNullOrEmpty() || request.StatusKey == a.StatusKey)
                && (request.Keyword.IsNullOrEmpty() ||  a.PropertyAddress.Contains(request.Keyword)
                || (a.Buyer.FirstName + " " + a.Buyer.LastName).Contains(request.Keyword))).ToListAsync(cancellationToken);

            var model = data.Select(b => new GetOfferListDto()
            {
                    CreatedDate = b.CreatedDate.ConvertToSpecialFormat(),
                    Id = b.Id,
                    OfferValidityDate = b.OfferValidityDate.ConvertToSpecialFormat(),
                    PurchasePrice = b.PurchasePrice,
                    Status =  GetStatus(b.StatusKey),
                    StatusKey =  b.StatusKey,
                    StatusReason = b.StatusReason,
                    HasCoBuyer = b.CoBuyer!= null && b.CoBuyer.IsActive,
                    UserId = b.CreatedByUserId,
                    UserName = $"{b.Buyer?.FirstName} {b.Buyer?.LastName}",
                    PropertyAddress = b.PropertyAddress
            }).ToList();

            return DefaultResponse<List<GetOfferListDto>>.Successful(model);
        }

        private string GetStatus(string key)
        {
            switch (key)
            {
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