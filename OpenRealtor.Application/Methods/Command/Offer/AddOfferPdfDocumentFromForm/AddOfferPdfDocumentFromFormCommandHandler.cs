using Azure.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using OpenRealtor.Persistence.migrations.mssql;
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
    public class AddOfferPdfDocumentFromFormCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IOfferService offerService, IBackgroundTaskQueue backgroundTaskQueue) : IRequestHandler<AddOfferPdfDocumentFromFormCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(AddOfferPdfDocumentFromFormCommand request, CancellationToken cancellationToken)
        {
            return await AddPdfDocumentHandle(request, cancellationToken);
        }

        public async Task<DefaultResponse> AddPdfDocumentHandle(AddOfferPdfDocumentFromFormCommand request, CancellationToken ct)
        {
            if (request.File is null || request.File.Length == 0)
                return DefaultResponse.Failure("FileIsRequired");

            var offerInfo = await context.Offers
                .Where(o => o.Id == EncryptDecryptHelper.Decrypt(request.OfferId).Value)
                .Select(o => new
                {
                    o.Id,
                    o.PropertyAddress,
                    BuyerName = o.Buyer.FirstName + " " + o.Buyer.LastName,
                    BuyerEmail = o.Buyer.Email,
                    CoBuyer = o.CoBuyer == null ? null : new
                    {
                        Name = o.CoBuyer.FirstName + " " + o.CoBuyer.LastName,
                        o.CoBuyer.Email
                    }
                })
                .AsNoTracking()
                .FirstOrDefaultAsync(ct);

            if (offerInfo is null)
                return DefaultResponse.Failure("OfferIsNotFound");

            var attachmentName = offerService.CreateAttachmentName(offerInfo.BuyerName, offerInfo.PropertyAddress);

            await using var s = request.File.OpenReadStream();

            // 1) I/O: stream ile yaz (transaction yok)
            await using (var input = request.File.OpenReadStream())
            {
                var len = checked((int)request.File.Length);
                var bytes = new byte[len];
                await s.ReadAsync(bytes, 0, len, ct);

                await offerService.UpdatePdfAttachment(
                    bytes,
                    offerInfo.Id,
                    request.TypeKey,
                    attachmentName,
                    ct);
            }


            if (request.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument)
                await UpdateOfferStatus(offerInfo.Id, ct);
            await context.SaveChangesAsync(ct);

            var tuple = (offerInfo.Id, offerInfo.PropertyAddress, offerInfo.BuyerName, offerInfo.BuyerEmail, offerInfo.CoBuyer?.Name, offerInfo.CoBuyer?.Email);

            backgroundTaskQueue.QueueBackgroundWorkItem(async _ => await SendMail(request.TypeKey, tuple, CancellationToken.None));

            return DefaultResponse.Successful();
        }

        private async Task UpdateOfferStatus(long offerId, CancellationToken cancellationToken)
        {
            var offer = await context.Offers.SingleAsync(a => a.Id == offerId, cancellationToken);

            offer.StatusKey = OfferStatusKeyModel.Received;
            offer.DmlType = DmlTypeModel.Update;
            offer.DmlDate = DateTime.Now;
            offer.DmlUserId = _userId;

            await context.OfferLogs.AddAsync(Domain.Entities.Offers.Offer.AddLog(offer), cancellationToken);

        }
        private async Task SendMail(string type, (long Id, string PropertyAddress, string BuyerName, string BuyerEmail, string coBuyerName, string coBuyerEmail) offer, CancellationToken cancellationToken)
        {
            switch (type)
            {
                case DocumentTypeKeyModel.CoBuyerPdfDocument:

                    await SendMailInfoQueryModel(EmailTypeModel.CompletedPdfSender, offer, cancellationToken);
                    break;
                case DocumentTypeKeyModel.BuyerPdfDocument:
                    if (offer.coBuyerEmail != null)
                    {
                        await SendMailInfoQueryModel(EmailTypeModel.PdfCoBuyerNeedSign, offer, cancellationToken);
                    }
                    await SendMailInfoQueryModel(EmailTypeModel.ReceivedBuyer, offer, cancellationToken);

                    await SendMailInfoQueryModel(EmailTypeModel.PdfReceive, offer, cancellationToken);
                    break;
            }
        }

        private async Task SendMailInfoQueryModel(string emailType, (long Id, string PropertyAddress, string BuyerName, string BuyerEmail, string coBuyerName, string coBuyerEmail) offer, CancellationToken ct)
        {
            await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel
            {
                CoBuyer = offer.coBuyerName == null ? null : new Common.Dto.SendMailInfoQueryModel
                {
                    Name = offer.coBuyerName,
                    Email = offer.coBuyerEmail
                },
                Address = offer.PropertyAddress,
                EmailType = emailType,
                OfferId = EncryptDecryptHelper.Encrypt(offer.Id),
                Date = DateTime.Now,
                Buyer = new Common.Dto.SendMailInfoQueryModel
                {
                    Name = offer.BuyerName,
                    Email = offer.BuyerEmail
                },
            }, ct);

        }
        private async Task UpdateOfferStatus(Domain.Entities.Offers.Offer offer, CancellationToken cancellationToken)
        {
            offer.StatusKey = OfferStatusKeyModel.Received;
            offer.DmlType = DmlTypeModel.Update;
            offer.DmlDate = DateTime.Now;
            offer.DmlUserId = _userId;

            await context.OfferLogs.AddAsync(Domain.Entities.Offers.Offer.AddLog(offer), cancellationToken);
        }
    }
}

