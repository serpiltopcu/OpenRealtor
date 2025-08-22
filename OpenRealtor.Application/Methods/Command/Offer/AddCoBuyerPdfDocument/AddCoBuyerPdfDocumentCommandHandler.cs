using Azure.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Offer.AddCoBuyerPdfDocument
{
    public class AddCoBuyerPdfDocumentCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IOfferService offerService) : IRequestHandler<AddCoBuyerPdfDocumentCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(AddCoBuyerPdfDocumentCommand request, CancellationToken cancellationToken)
        {
            return await AddPdfDocumentHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddPdfDocumentHandle(AddCoBuyerPdfDocumentCommand request, CancellationToken cancellationToken)
        {
            using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            var offer = await context.Offers
                      .Include(a => a.Buyer)
                .Include(a => a.CoBuyer)
                .FirstOrDefaultAsync(a => a.Id == EncryptDecryptHelper.Decrypt(request.OfferId).Value, cancellationToken);

            if (offer == null)
            {
                return DefaultResponse.Failure("Offer not found");
            }

            var data = await offerService.AddPdfDocument(request.File, request.OfferId, DocumentTypeKeyModel.CoBuyerPdfDocument, cancellationToken);

            await AddOfferDocument(data.Result, request.OfferId, request.TypeKey, cancellationToken);
            await UpdateOfferStatus(offer, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel()
            {
                Buyer = new Common.Dto.SendMailInfoQueryModel
                {
                    Name = $"{offer.Buyer.FirstName} {offer.Buyer.LastName}",
                    Email = offer.Buyer.Email
                },
                Pdf = request.File,
                EmailType = EmailTypeModel.PdfSender
            }, cancellationToken);

            await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel()
            {
                CoBuyer = new Common.Dto.SendMailInfoQueryModel
                {
                    Name = $"{offer.CoBuyer.FirstName} {offer.CoBuyer.LastName}",
                    Email = offer.CoBuyer.Email
                },
                Pdf = request.File,
                EmailType = EmailTypeModel.PdfCoBuyerSender
            }, cancellationToken);

            await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel()
            {
                Buyer = new Common.Dto.SendMailInfoQueryModel
                {
                    Name = $"{offer.Buyer.FirstName} {offer.Buyer.LastName}"
                },
                Pdf = request.File,
                EmailType = EmailTypeModel.PdfReceive,
            }, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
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
        
        private async Task UpdateOfferStatus(Domain.Entities.Offers.Offer offer, CancellationToken cancellationToken)
        {
            offer.StatusKey = OfferStatusKeyModel.Received;
            offer.DmlType = DmlTypeModel.Update;
            offer.DmlDate = DateTime.UtcNow;
            offer.DmlUserId = _userId;

           await context.OfferLogs.AddAsync(Domain.Entities.Offers.Offer.AddLog(offer), cancellationToken);
        }
    }
}

