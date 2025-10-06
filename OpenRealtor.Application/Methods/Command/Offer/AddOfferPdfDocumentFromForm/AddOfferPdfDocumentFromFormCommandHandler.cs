using Azure.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Dto.UsertModels;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Threading;

namespace OpenRealtor.Application.Methods.Command.Offer.AddOfferPdfDocumentFromForm
{
    public class AddOfferPdfDocumentFromFormCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IOfferService offerService) : IRequestHandler<AddOfferPdfDocumentFromFormCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(AddOfferPdfDocumentFromFormCommand request, CancellationToken cancellationToken)
        {
            return await AddPdfDocumentHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddPdfDocumentHandle(AddOfferPdfDocumentFromFormCommand request, CancellationToken cancellationToken)
        {
            using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            if (request.File == null || request.File.Length == 0)
                return DefaultResponse.Failure("FileIsRequired");

            var offer = await context.Offers
                        .Include(a => a.Buyer)
                        .Include(a => a.CoBuyer)
                        .FirstOrDefaultAsync(a => a.Id == EncryptDecryptHelper.Decrypt(request.OfferId).Value, cancellationToken);

            if (offer == null)
            {
                return DefaultResponse.Failure("OfferIsNotFound");
            }

            string attachmentName = offerService.CreateAttachmentName(offer.Buyer.FirstName + " " + offer.Buyer.LastName, offer.PropertyAddress);


            await using var input = request.File.OpenReadStream();
            using var ms = new MemoryStream();
            await input.CopyToAsync(ms, cancellationToken);
            var bytes = ms.ToArray();

            await offerService.UpdatePdfAttachment(bytes, offer.Id, request.TypeKey, attachmentName, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            await SendMail(request.TypeKey, offer, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return DefaultResponse.Successful();
        }

        private async Task SendMail(string type, Domain.Entities.Offers.Offer offer, CancellationToken cancellationToken)
        {
            switch (type)
            {
                case DocumentTypeKeyModel.CoBuyerPdfDocument:

                    await SendMailInfoQueryModel(EmailTypeModel.CompletedPdfSender, offer, cancellationToken);
                    break;
                case DocumentTypeKeyModel.BuyerPdfDocument:
                    if (offer.CoBuyer != null)
                    {
                        await SendMailInfoQueryModel(EmailTypeModel.PdfCoBuyerNeedSign, offer, cancellationToken);
                    }
                    await SendMailInfoQueryModel(EmailTypeModel.ReceivedBuyer, offer, cancellationToken);

                    await SendMailInfoQueryModel(EmailTypeModel.PdfReceive, offer, cancellationToken);
                    break;
            }
        }

        private async Task SendMailInfoQueryModel(string emailType, Domain.Entities.Offers.Offer offer, CancellationToken ct)
        {
            await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel
            {
                CoBuyer = offer.CoBuyer == null ? null : new Common.Dto.SendMailInfoQueryModel
                {
                    Name = $"{offer.CoBuyer?.FirstName} {offer.CoBuyer?.LastName}",
                    Email = offer.CoBuyer?.Email
                },
                Address = offer.PropertyAddress,
                EmailType = emailType,
                OfferId = EncryptDecryptHelper.Encrypt(offer.Id),
                Date = DateTime.UtcNow,
                Buyer = new Common.Dto.SendMailInfoQueryModel
                {
                    Name = $"{offer.Buyer.FirstName} {offer.Buyer.LastName}",
                    Email = offer.Buyer.Email
                },
            }, ct);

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

