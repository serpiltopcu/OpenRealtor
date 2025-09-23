using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Query.Admin.Offer.GetDocumentListByOfferId;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Dto.UsertModels;
using Shared.Helper;
using Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.Admin.Offer.GetDocumentListByOfferId
{
    public class GetDocumentListByOfferIdQueryHandler(IOpenRealtorContext context, IAdminService adminService) : IRequestHandler<GetDocumentListByOfferIdQuery, DefaultResponse<List<GetDocumentListByOfferIdDto>>>
    {

        public async Task<DefaultResponse<List<GetDocumentListByOfferIdDto>>> Handle(GetDocumentListByOfferIdQuery request, CancellationToken cancellationToken)
        {
            return await GetDocumentListByOfferId(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetDocumentListByOfferIdDto>>> GetDocumentListByOfferId(GetDocumentListByOfferIdQuery request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse<List<GetDocumentListByOfferIdDto>>.Failure("Admin:YouAreNotAdmin");

            var offerInfo = await context.Offers
                .Include(a => a.Documents)
                .ThenInclude(a => a.Document)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == request.OfferId && a.CreatedByUserId == request.UserId, cancellationToken);

            if (offerInfo == null)
                return DefaultResponse<List<GetDocumentListByOfferIdDto>>.Failure("OfferIsNotFound");


            var model =  offerInfo.Documents.Where(a=>a.TypeKey == DocumentTypeKeyModel.PreApproval || a.TypeKey == DocumentTypeKeyModel.CheckDocument).Select(a => new GetDocumentListByOfferIdDto()
            {
                ContentType = a.Document.ContentType,
                FileName = a.Document.FileName,
                File = a.Document.File,
                Type = a.TypeKey == UserDocumentTypeKeyModel.PreApproval ? "Pre-Approval" : "Initial-Deposit"
            }).ToList();

            return DefaultResponse<List<GetDocumentListByOfferIdDto>>.Successful(model);
        }
    }
}

