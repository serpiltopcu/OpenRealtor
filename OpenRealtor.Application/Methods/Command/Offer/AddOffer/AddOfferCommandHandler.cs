using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Dto;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.AddOffer
{
    public class AddOfferCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IOfferService offerService, IAdminService adminService)
        : IRequestHandler<AddOfferCommand, DefaultResponse<string>>
    {
        private readonly long _userId = currentUserService.GetUserId();

        public async Task<DefaultResponse<string>> Handle(AddOfferCommand request, CancellationToken ct)
        {
            await using var tx = await context.Database.BeginTransactionAsync(ct);

            var draftId = EncryptDecryptHelper.Decrypt(request.DraftId);
            var offer = await CheckHasAndGetDraftOffer(request.PropertyAddress, draftId, ct);

            if (offer == null)
                offer = await AddOffer(request, ct);

            string attachmentName = null;

            var upsert = MapToUpsert(request);

            await offerService.UpdateOffer(offer, upsert, ct, request.IsDraft ? request.CurrentStep : 0);

            if (upsert.ContingencyData != null)
                await offerService.UpdateContingency(offer, upsert, ct);

            if (upsert.EscalationClause != null)
                await offerService.UpdateEscalationClause(offer, upsert, ct);

            if (upsert.Buyer != null)
                await offerService.UpdateBuyer(offer, upsert, ct);

            if (upsert.CoBuyer != null)
                await offerService.UpdateCoBuyer(offer, upsert, ct);

            await offerService.UpdateDocument(offer, upsert, ct);

            if (!upsert.ReferralSourceTypeKey.IsNullOrEmpty())
                await AddReferrerSource(offer.Id, upsert.ReferralSourceTypeKey, upsert.ReferralOtherText, ct);

            if (!request.IsDraft)
            {
                attachmentName = offerService.CreateAttachmentName(request.Buyer.FirstName+ " "+request.Buyer.LastName, request.PropertyAddress);

                offer.IsDraft = false;
                offer.StatusKey = upsert.Buyer?.WillBuyWithSomeoneElse == true
                    ? OfferStatusKeyModel.WaitingCoBuyerSignature
                    : OfferStatusKeyModel.Received;

                await offerService.UpdatePdfAttachment(request.PdfAttachment, offer.Id, DocumentTypeKeyModel.BuyerPdfDocument, attachmentName, ct);
            }

            await context.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            if (!request.IsDraft)
            {
                try
                {
                    if (adminService.IsAdmin())
                    {
                        await SendMailInfoQueryModel(EmailTypeModel.PdfBuyerNeedSign, offer, request, ct);

                    }
                    else { 

                    if (request.Buyer?.WillBuyWithSomeoneElse == true && request.CoBuyer != null)
                    {
                        await SendMailInfoQueryModel(EmailTypeModel.PdfCoBuyerNeedSign, offer, request, ct);
                    }
                    await SendMailInfoQueryModel(EmailTypeModel.ReceivedBuyer, offer, request, ct);


                    await SendMailInfoQueryModel(EmailTypeModel.PdfReceive, offer, request, ct);
                    }
                }
                catch
                {

                }
            }

            return DefaultResponse<string>.Successful(EncryptDecryptHelper.Encrypt(offer.Id));
        }

        private async Task SendMailInfoQueryModel(string emailType, Domain.Entities.Offers.Offer offer, AddOfferCommand request, CancellationToken ct)
        {
            await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel
            {
                CoBuyer = request.CoBuyer == null ? null : new Common.Dto.SendMailInfoQueryModel
                {
                    Name = $"{request.CoBuyer?.FirstName} {request.CoBuyer?.LastName}",
                    Email = request.CoBuyer?.Email
                },                
                Address = offer.PropertyAddress,
                EmailType = emailType,
                OfferId = EncryptDecryptHelper.Encrypt(offer.Id),
                Date = DateTime.UtcNow,
                Buyer = new Common.Dto.SendMailInfoQueryModel
                {
                    Name = $"{request.Buyer.FirstName} {request.Buyer.LastName}",
                    Email = request.Buyer.Email
                },
            }, ct);
        }

        /// <summary>
        /// AddOfferCommand → UpsertOfferCommandModel map. OfferService.Update* metodlarıyla uyum için.
        /// </summary>
        private static AddOfferCommand MapToUpsert(AddOfferCommand req)
        {
            return new AddOfferCommand
            {
                PropertyAddress = req.PropertyAddress,
                PropertyUsingTypeKey = req.PropertyUsingTypeKey,
                PurchasePrice = req.PurchasePrice,
                OfferValidityDate = req.OfferValidityDate,
                PayOptionTypeKey = req.PayOptionTypeKey,
                DownPayment = req.DownPayment,
                InitialDeposit = req.InitialDeposit,
                AdditionalDeposit = req.AdditionalDeposit,
                PSSignDate = req.PSSignDate,
                ClosingDate = req.ClosingDate,
                ClosingTime = req.ClosingTime,
                OfferValidityTime = req.OfferValidityTime,
                BuyerCommissionRate = req.BuyerCommissionRate,
                Buyer = req.Buyer,
                CoBuyer = req.CoBuyer,
                ContingencyData = req.ContingencyData,
                EscalationClause = req.EscalationClause,

                CheckDocuments = req.CheckDocuments,
                PreApprovalDocuments = req.PreApprovalDocuments,

                ReferralSourceTypeKey = req.ReferralSourceTypeKey,
                ReferralOtherText = req.ReferralOtherText,

                CurrentStep = req.CurrentStep
            };
        }

        private async Task<Domain.Entities.Offers.Offer> CheckHasAndGetDraftOffer(string address, long? id, CancellationToken ct)
        {
            var draft = await context.Offers
                .Include(a => a.Buyer)
                .Include(a => a.CoBuyer)
                .Include(a => a.Contingencies)
                .Include(a => a.EscalationClause)
                .Include(a => a.Documents)
                .Include(a => a.ReferralSource)
                .FirstOrDefaultAsync(a =>
                    a.CreatedByUserId == _userId
                    && a.IsDraft
                    && ((id != null && a.Id == id) || a.PropertyAddress == address),
                    ct);

            return draft;
        }

        private async Task<Domain.Entities.Offers.Offer> AddOffer(AddOfferCommand request, CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            var dto = new Domain.Entities.Offers.Offer
            {
                AdditionalDeposit = request.AdditionalDeposit,
                ClosingDate = request.ClosingDate.ConvertStringToDatetime(),
                CreatedByUserId = _userId,
                CreatedDate = now,
                DmlDate = now,
                DmlType = DmlTypeModel.Insert,
                DownPayment = request.DownPayment,
                DownPaymentTypeKey = DownPaymentTypeKeyModel.Percent,
                IsActive = true,
                InitialDeposit = request.InitialDeposit,
                OfferValidityDate = request.OfferValidityDate.ConvertStringToDatetime(),
                PropertyAddress = request.PropertyAddress,
                PropertyUsingTypeKey = request.PropertyUsingTypeKey,
                PSSignDate = request.PSSignDate.ConvertStringToDatetime(),
                ClosingTime = request.ClosingTime,
                OfferValidityTime = request.OfferValidityTime,
                PayOptionTypeKey = request.PayOptionTypeKey,
                PurchasePrice = request.PurchasePrice,
                StatusKey = request.IsDraft ? OfferStatusKeyModel.Draft : (request.Buyer.WillBuyWithSomeoneElse
                        ? OfferStatusKeyModel.WaitingCoBuyerSignature
                        : OfferStatusKeyModel.Received),
                IsDraft = request.IsDraft,
                CurrentStep = request.CurrentStep,
                BuyerCommissionRate = request.BuyerCommissionRate,
            };

            await context.Offers.AddAsync(dto, ct);
            await context.SaveChangesAsync(ct);

            if (request.Buyer != null)
            {
                dto.Buyer = new Domain.Entities.Offers.Buyer
                {
                    FirstName = request.Buyer.FirstName,
                    LastName = request.Buyer.LastName,
                    Address = request.Buyer.Address,
                    Email = request.Buyer.Email,
                    PhoneNumber = request.Buyer.PhoneNumber,
                    SignatureBase64 = request.Buyer.SignatureImage,
                    SignatureDate = request.Buyer.SignatureAt.ConvertStringToDatetime(),
                    CreatedByUserId = _userId,
                    CreatedDate = now,
                    IsActive = true,
                    OfferId = dto.Id
                };

                _ = await offerService.UpdateUserInfo(request.Buyer, ct);
            }

            if (request.Buyer?.WillBuyWithSomeoneElse == true && request.CoBuyer != null)
            {
                dto.CoBuyer = new Domain.Entities.Offers.CoBuyer
                {
                    Address = request.CoBuyer.Address,
                    Email = request.CoBuyer.Email,
                    FirstName = request.CoBuyer.FirstName,
                    LastName = request.CoBuyer.LastName,
                    PhoneNumber = request.CoBuyer.PhoneNumber,
                    IsSameAddressWithBuyer = request.CoBuyer.IsSameAddressWithBuyer,
                    IsActive = true,
                    CreatedByUserId = _userId,
                    CreatedDate = now,
                    OfferId = dto.Id
                };
            }

            if (request.EscalationClause != null && request.EscalationClause.IsSelect)
            {
                dto.EscalationClause = new Domain.Entities.Offers.EscalationClause
                {
                    IncrementAmount = request.EscalationClause.IncrementAmount,
                    MaximumOfferPrice = request.EscalationClause.MaximumOfferPrice,
                    CreatedByUserId = _userId,
                    CreatedDate = now,
                    OfferId = dto.Id
                };
            }

            return dto;
        }

        private async Task<DefaultResponse<string>> AddReferrerSource(long offerId, string referrerSource, string otherText, CancellationToken ct)
        {
            if (referrerSource.IsNullOrEmpty())
                return DefaultResponse<string>.Successful();

            await context.ReferralSources.AddAsync(new Domain.Entities.General.ReferralSource
            {
                OfferId = offerId,
                IsActive = true,
                SourceKey = referrerSource,
                OtherText = otherText,
                CreatedDate = DateTime.UtcNow,
                CreatedByUserId = _userId
            }, ct);

            return DefaultResponse<string>.Successful();
        }
    }
}
