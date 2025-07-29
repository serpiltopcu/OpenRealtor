using Azure.Core;
using MediatR;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Offer.AddPdfDocument
{
    public class AddPdfDocumentCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IOfferService offerService) : IRequestHandler<AddPdfDocumentCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(AddPdfDocumentCommand request, CancellationToken cancellationToken)
        {
            return await AddPdfDocumentHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddPdfDocumentHandle(AddPdfDocumentCommand request, CancellationToken cancellationToken)
        {
            var data = await offerService.AddPdfDocument(request.File, request.OfferId, DocumentTypeKeyModel.CoBuyerPdfDocument, cancellationToken);

            await AddOfferDocument(data.Result, request.OfferId, request.TypeKey, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }

        private async Task AddOfferDocument(long userDocId, string offerId, string type, CancellationToken cancellationToken)
        {
            var doc = new Domain.Entities.Offers.OfferDocument()
            {
                OfferId = EncryptDecryptHelper.Decrypt(offerId).Value,
                UserDocumentId = userDocId,
                CreatedByUserId = _userId,
                CreatedDate = DateTime.Now,
                DmlType = DmlTypeModel.Insert,
                TypeKey = type,
                IsActive = true
            };
            await context.OfferDocuments.AddAsync(doc, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
            await context.OfferDocumentLogs.AddAsync(OfferDocument.AddLog(doc), cancellationToken);
        }
    }
}

