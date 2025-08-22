using Azure.Core;
using Humanizer;
using MediatR;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Interfaces;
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
using System.Security.AccessControl;
using System.Threading;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.AddOffer
{
    public class AddOfferCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IOfferService offerService) : IRequestHandler<AddOfferCommand, DefaultResponse<string>>
    {
        private readonly long _userId = currentUserService.GetUserId();
        private readonly DateTime _sysdate = DateTime.UtcNow;
        public async Task<DefaultResponse<string>> Handle(AddOfferCommand request, CancellationToken cancellationToken)
        {
            return await AddOfferHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse<string>> AddOfferHandle(AddOfferCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            long? draftId = null;

            var draftOffer = await CheckHasAndGetDraftOffer(request.PropertyAddress, EncryptDecryptHelper.Decrypt(request.DraftId), cancellationToken);

            if (draftOffer != null)
            {
                draftId = draftOffer.Id;

                await offerService.UpdateOffer(draftOffer, request, cancellationToken, request.IsDraft ? request.CurrentStep : 0);

                if (request.ContingencyData != null)
                    _ = await offerService.UpdateContingency(draftOffer, request, cancellationToken);

                if (request.EscalationClause != null)
                    _ = await offerService.UpdateEscalationClause(draftOffer, request, cancellationToken);

                if (request.Buyer != null)
                    _ = await offerService.UpdateBuyer(draftOffer, request, cancellationToken);

                if (request.CoBuyer != null)
                    _ = await offerService.UpdateCoBuyer(draftOffer, request, cancellationToken);

                _ = await offerService.UpdateDocument(draftOffer, request, cancellationToken);

            }

            if (draftOffer == null)
            {
                Domain.Entities.Offers.Offer dto = await AddOffer(request, cancellationToken);
                draftId = dto.Id;
                _ = AddContingency(request, dto);
                _ = await offerService.AddDocuments(request.CheckDocuments, DocumentTypeKeyModel.CheckDocument, dto.Id, cancellationToken);
                _ = await offerService.AddDocuments(request.PreApprovalDocuments, DocumentTypeKeyModel.PreApproval, dto.Id, cancellationToken);
                _ = await AddReferrerSource(dto.Id, request.ReferralSourceTypeKey, request.ReferralOtherText, cancellationToken);
            }

            if (draftOffer != null && !request.IsDraft)
            {
                draftOffer.IsDraft = false;
                draftOffer.StatusKey = OfferStatusKeyModel.Received;
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            if (!request.IsDraft)
            {
                await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel()
                {
                    Buyer = new Common.Dto.SendMailInfoQueryModel
                    {
                        Name = $"{request.Buyer.FirstName} {request.Buyer.LastName}",
                        Email = request.Buyer.Email
                    },
                    Pdf = request.PdfAttachment,
                    EmailType = EmailTypeModel.PdfSender,
                    Date = DateTime.UtcNow
                }, cancellationToken);

                await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel()
                {
                    CoBuyer = new Common.Dto.SendMailInfoQueryModel
                    {
                        Name = $"{request.CoBuyer.FirstName} {request.CoBuyer.LastName}",
                        Email = request.CoBuyer.Email,
                    },
                    Pdf = request.PdfAttachment,
                    EmailType = EmailTypeModel.PdfCoBuyerNeedSign,
                    OfferId = EncryptDecryptHelper.Encrypt(draftId.Value) ,
                    Date = DateTime.UtcNow
                }, cancellationToken);

                await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel()
                {
                    Buyer = new Common.Dto.SendMailInfoQueryModel
                    {
                        Name = $"{request.Buyer.FirstName} {request.Buyer.LastName}"
                    },
                    Pdf = request.PdfAttachment,
                    EmailType = EmailTypeModel.PdfReceive,
                    Date = DateTime.UtcNow
                }, cancellationToken);
            }

            return DefaultResponse<string>.Successful(EncryptDecryptHelper.Encrypt(draftId.Value));
        }

        private async Task<Domain.Entities.Offers.Offer> CheckHasAndGetDraftOffer(string address, long? id, CancellationToken cancellationToken)
        {
            var draft = await context.Offers
                .Include(a => a.Buyer)
                .Include(a => a.CoBuyer)
                .Include(a => a.Contingencies)
                .Include(a => a.EscalationClause)
                .Include(a => a.Documents)
                .FirstOrDefaultAsync(a => a.CreatedByUserId == _userId && a.IsDraft && ((id != null && a.Id == id) || a.PropertyAddress == address), cancellationToken);

            return draft;

        }

        private async Task<Domain.Entities.Offers.Offer> AddOffer(AddOfferCommand request, CancellationToken cancellationToken)
        {
            var dto = new Domain.Entities.Offers.Offer()
            {
                AdditionalDeposit = request.AdditionalDeposit,
                ClosingDate = request.ClosingDate.ConvertStringToDatetime(),
                CreatedByUserId = _userId,
                CreatedDate = _sysdate,
                DmlDate = _sysdate,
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
                StatusKey = request.Buyer.WillBuyWithSomeoneElse ? OfferStatusKeyModel.WaitingCoBuyerSignature : OfferStatusKeyModel.Received,
                IsDraft = request.IsDraft,
                CurrentStep = request.CurrentStep
            };
            await context.Offers.AddAsync(dto, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            if (request.Buyer != null)
            {
                dto.Buyer = new Domain.Entities.Offers.Buyer()
                {
                    FirstName = request.Buyer.FirstName,
                    LastName = request.Buyer.LastName,
                    Address = request.Buyer.Address,
                    Email = request.Buyer.Email,
                    PhoneNumber = request.Buyer.PhoneNumber,
                    SignatureBase64 = request.Buyer.SignatureImage,
                    SignatureDate = request.Buyer.SignatureAt.ConvertStringToDatetime(),
                    CreatedByUserId = _userId,
                    CreatedDate = _sysdate,
                    IsActive = true,
                    OfferId = dto.Id
                };

                _ = await UpdateUserAddress(request.Buyer.Address, cancellationToken);
            }

            if (request.CoBuyer != null)
            {
                if (request.Buyer.WillBuyWithSomeoneElse && request.CoBuyer != null)
                {
                    dto.CoBuyer = new Domain.Entities.Offers.CoBuyer()
                    {
                        Address = request.CoBuyer.Address,
                        Email = request.CoBuyer.Email,
                        FirstName = request.CoBuyer.FirstName,
                        LastName = request.CoBuyer.LastName,
                        PhoneNumber = request.CoBuyer.PhoneNumber,
                        IsSameAddressWithBuyer = request.CoBuyer.IsSameAddressWithBuyer,
                        IsActive = true,
                        CreatedByUserId = _userId,
                        CreatedDate = _sysdate,
                        OfferId = dto.Id
                    };
                }
            }

            if (request.EscalationClause != null && request.EscalationClause.IsSelect)
            {
                dto.EscalationClause = new Domain.Entities.Offers.EscalationClause()
                {
                    IncrementAmount = request.EscalationClause.IncrementAmount,
                    MaximumOfferPrice = request.EscalationClause.MaximumOfferPrice,
                    CreatedByUserId = _userId,
                    CreatedDate = _sysdate,
                    OfferId = dto.Id
                };
            }
            return dto;
        }


        private async Task<DefaultResponse> UpdateUserAddress(string address, CancellationToken cancellationToken)
        {
            var userInfo = await context.Users.FirstAsync(a => a.Id == currentUserService.GetUserId(), cancellationToken);

            userInfo.Address = address;

            return DefaultResponse.Successful();

        }
        private async Task<DefaultResponse<string>> AddReferrerSource(long offerId, string referrerSource, string otherText, CancellationToken cancellationToken)
        {
            if (referrerSource.IsNullOrEmpty()) return DefaultResponse<string>.Successful();

            await context.ReferralSources.AddAsync(new Domain.Entities.General.ReferralSource()
            {
                OfferId = offerId,
                IsActive = true,
                SourceKey = referrerSource,
                OtherText = otherText,
                CreatedDate = _sysdate,
                CreatedByUserId = _userId
            }, cancellationToken);
            return DefaultResponse<string>.Successful();
        }

        private Domain.Entities.Offers.Offer AddContingency(AddOfferCommand request, Domain.Entities.Offers.Offer dto)
        {
            if (request.ContingencyData != null)
            {
                if (request.ContingencyData.OtherContingency.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                    {
                        Address = request.ContingencyData.OtherContingency.Address,
                        IsSelect = request.ContingencyData.OtherContingency.IsSelect,
                        TypeKey = ContingencyTypeKeyModel.Other,
                        CreatedByUserId = _userId,
                        CreatedDate = _sysdate,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending
                    });

                if (request.ContingencyData.LeadPaint.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                    {
                        IsSelect = request.ContingencyData.LeadPaint.IsSelect,
                        TypeKey = ContingencyTypeKeyModel.LeadPaint,
                        CreatedByUserId = _userId,
                        CreatedDate = _sysdate,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending
                    });

                if (request.ContingencyData.Pest.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                    {
                        IsSelect = request.ContingencyData.Pest.IsSelect,
                        FromDate = request.ContingencyData.Pest.FromDate.ConvertStringToDatetime(),
                        ToDate = request.ContingencyData.Pest.ToDate.ConvertStringToDatetime(),
                        TypeKey = ContingencyTypeKeyModel.PEST,
                        CreatedByUserId = _userId,
                        CreatedDate = _sysdate,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending
                    });

                if (request.ContingencyData.Radon.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                    {
                        IsSelect = request.ContingencyData.Radon.IsSelect,
                        FromDate = request.ContingencyData.Radon.FromDate.ConvertStringToDatetime(),
                        ToDate = request.ContingencyData.Radon.ToDate.ConvertStringToDatetime(),
                        TypeKey = ContingencyTypeKeyModel.Radon,
                        CreatedByUserId = _userId,
                        CreatedDate = _sysdate,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending
                    });

                if (request.ContingencyData.Inspection.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                    {
                        IsSelect = request.ContingencyData.Inspection.IsSelect,
                        FromDate = request.ContingencyData.Inspection.FromDate.ConvertStringToDatetime(),
                        ToDate = request.ContingencyData.Inspection.ToDate.ConvertStringToDatetime(),
                        DefectAllowance = request.ContingencyData.Inspection.DefectAllowance,
                        IsDefectAllowance = request.ContingencyData.Inspection.IsDefectAllowance,
                        TypeKey = ContingencyTypeKeyModel.Inspection,
                        CreatedByUserId = _userId,
                        CreatedDate = _sysdate,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending
                    });

                if (request.ContingencyData.Mortgage.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                    {
                        IsSelect = request.ContingencyData.Mortgage.IsSelect,
                        FromDate = request.ContingencyData.Mortgage.FromDate.ConvertStringToDatetime(),
                        ToDate = request.ContingencyData.Mortgage.ToDate.ConvertStringToDatetime(),
                        TypeKey = ContingencyTypeKeyModel.Mortgage,
                        CreatedByUserId = _userId,
                        CreatedDate = _sysdate,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending
                    });
            }

            return dto;
        }



    }
}
