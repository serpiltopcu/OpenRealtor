using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Microsoft.IdentityModel.Tokens;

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

            var query = context.Offers
                .Include(a => a.Buyer)
                .Include(a => a.CoBuyer)
                .AsNoTracking()
                .Where(a => a.IsActive && !a.IsDraft);

            if (!request.Keyword.IsNullOrEmpty())

                query = query.Where(a => a.PropertyAddress.Contains(request.Keyword) 
                || (a.Buyer.FirstName + " " + a.Buyer.LastName).Contains(request.Keyword));

            if(!request.StatusKey.IsNullOrEmpty())
                query = query.Where(a => a.StatusKey == request.StatusKey);

            query = (request.Type, request.Sort?.ToLower()) switch
            {
                ("User", "desc") => query.OrderByDescending(a => a.Buyer.FirstName)
                                         .ThenByDescending(a => a.Buyer.LastName),
                ("User", _) => query.OrderBy(a => a.Buyer.FirstName)
                                         .ThenBy(a => a.Buyer.LastName),

                ("PropertyAddress", "desc") => query.OrderByDescending(a => a.PropertyAddress),
                ("PropertyAddress", _) => query.OrderBy(a => a.PropertyAddress),

                ("PurchasePrice", "desc") => query.OrderByDescending(a => a.PurchasePrice),
                ("PurchasePrice", _) => query.OrderBy(a => a.PurchasePrice),

                ("OfferValidityDate", "desc") => query.OrderByDescending(a => a.OfferValidityDate),
                ("OfferValidityDate", _) => query.OrderBy(a => a.OfferValidityDate),

                ("CreatedDate", "desc") => query.OrderByDescending(a => a.CreatedDate),
                ("CreatedDate", _) => query.OrderBy(a => a.CreatedDate),

                ("Cobuyer", "desc") => query.OrderByDescending(a => a.CoBuyer != null && a.CoBuyer.IsActive),
                ("Cobuyer", _) => query.OrderBy(a => a.CoBuyer != null && a.CoBuyer.IsActive),

                // DEFAULT fallback
                _ => query.OrderByDescending(a => a.Id)
            };


            var data = await query
                .Skip(request.Skip)
                .Take(request.Take)
                .ToListAsync(cancellationToken);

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
            return key switch
            {
                OfferStatusKeyModel.Received => "Received",
                OfferStatusKeyModel.Accepted => "Accepted",
                OfferStatusKeyModel.Submitted => "Submitted",
                OfferStatusKeyModel.Rejected => "Rejected",
                OfferStatusKeyModel.CounterOffer => "Counter Offer",
                _ => "Draft",
            };
        }
    }
}