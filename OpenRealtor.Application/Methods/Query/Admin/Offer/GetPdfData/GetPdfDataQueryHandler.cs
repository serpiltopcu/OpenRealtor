using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Common.Services;
using OpenRealtor.Application.Methods.Query.Admin.Offer.GetOfferList;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.Admin.Offer.GetPdfData
{
    public class GetPdfDataQueryHandler(IOpenRealtorContext context,  IAdminService adminService) : IRequestHandler<GetPdfDataQuery, DefaultResponse<GetPdfDataDto>>
    {

        public async Task<DefaultResponse<GetPdfDataDto>> Handle(GetPdfDataQuery request, CancellationToken cancellationToken)
        {
            return await GetPdf(request, cancellationToken);
        }

        private async Task<DefaultResponse<GetPdfDataDto>> GetPdf(GetPdfDataQuery request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse<GetPdfDataDto>.Failure("Admin:YouAreNotAdmin");

            var offerInfo = await context.Offers
                .Include(a => a.Documents)
                .ThenInclude(a => a.Document)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == request.OfferId, cancellationToken);

            if (offerInfo == null)
                return DefaultResponse<GetPdfDataDto>.Failure("OfferIsNotFound");

            var pdf = offerInfo.Documents.Where(a => a.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument || a.TypeKey == DocumentTypeKeyModel.BuyerPdfDocument).ToList();

            return DefaultResponse<GetPdfDataDto>.Successful(new GetPdfDataDto()
            {
                File = pdf.Count == 2 ? pdf.First(a => a.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument).Document.File : pdf.FirstOrDefault()?.Document?.File
            });
        }
    }
}
