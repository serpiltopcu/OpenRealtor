using MediatR;
using Microsoft.EntityFrameworkCore;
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

namespace OpenRealtor.Application.Methods.Query.Offer.GetPdfDocumentByOfferId
{
    public class GetPdfDocumentByOfferIdQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetPdfDocumentByOfferIdQuery, DefaultResponse<GetPdfDocumentByOfferIdDto>>
    {

        public async Task<DefaultResponse<GetPdfDocumentByOfferIdDto>> Handle(GetPdfDocumentByOfferIdQuery request, CancellationToken cancellationToken)
        {
            return await GetPdf(request, cancellationToken);
        }

        private async Task<DefaultResponse<GetPdfDocumentByOfferIdDto>> GetPdf(GetPdfDocumentByOfferIdQuery request, CancellationToken cancellationToken)
        {
            var offerInfo = await context.Offers
                .Include(a=>a.Documents)
                .ThenInclude(a=>a.Document)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == EncryptDecryptHelper.Decrypt(request.OfferId).Value, cancellationToken);

            if (offerInfo == null)
                return DefaultResponse<GetPdfDocumentByOfferIdDto>.Failure("OfferIsNotFound");

            var pdf = offerInfo.Documents.Where(a => a.TypeKey == DocumentTypeKeyModel.MADocument || a.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument || a.TypeKey == DocumentTypeKeyModel.BuyerPdfDocument).ToList();

            if (pdf.Count == 0)
                return DefaultResponse<GetPdfDocumentByOfferIdDto>.Failure("PdfIsNotFound");

            return DefaultResponse<GetPdfDocumentByOfferIdDto>.Successful(new GetPdfDocumentByOfferIdDto()
            {
                File = pdf.Any(a => a.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument) ? pdf.First(a=>a.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument).Document.File : pdf.First(a => a.TypeKey == DocumentTypeKeyModel.BuyerPdfDocument).Document.File,
                IsFirstOffer = pdf.Any(a => a.TypeKey == DocumentTypeKeyModel.MADocument),
                MAFile = pdf.Any(a => a.TypeKey == DocumentTypeKeyModel.MADocument) ? pdf.First(a => a.TypeKey == DocumentTypeKeyModel.MADocument).Document.File : null
            });
        }
    }
}
