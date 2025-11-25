using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Common.Services;
using OpenRealtor.Application.Methods.Query.Offer.GetDetail;
using OpenRealtor.Domain.Entities.Offers;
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

namespace OpenRealtor.Application.Methods.Query.Offer.GetDetail
{
    public class GetDetailQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IOfferService offerService) : IRequestHandler<GetDetailQuery, DefaultResponse<GetDetailDto>>
    {
        public async Task<DefaultResponse<GetDetailDto>> Handle(GetDetailQuery request, CancellationToken cancellationToken)
        {
            return await GetDetail(request, cancellationToken);
        }

        private async Task<DefaultResponse<GetDetailDto>> GetDetail(GetDetailQuery request, CancellationToken cancellationToken)
        {
            var id = EncryptDecryptHelper.Decrypt(request.Id);
            if (id == null)
                return DefaultResponse<GetDetailDto>.Failure("OfferIsNotFound");

            var offerDetail = await context.Offers
                .Include(a => a.Contingencies)
                .ThenInclude(a => a.OfferContingencyDetails)
                .Include(a => a.EscalationClause)
                .Include(a => a.CoBuyer)
                .Include(a => a.Buyer)
                .Include(a => a.Documents)
                .ThenInclude(a => a.Document)
                .Include(a => a.ReferralSource)
                .AsSplitQuery()
                .FirstOrDefaultAsync(a => a.Id == id.Value, cancellationToken);
            if (offerDetail == null)
                return DefaultResponse<GetDetailDto>.Failure("OfferIsNotFound");

            var dto = new GetDetailDto()
            {
                Id = request.Id,
                AdditionalDeposit = offerDetail.AdditionalDeposit,
                ClosingDate = offerDetail.ClosingDate,
                DownPayment = offerDetail.DownPayment,
                InitialDeposit = offerDetail.InitialDeposit,
                OfferValidityDate = offerDetail.OfferValidityDate,
                PropertyUsingTypeKey = offerDetail.PropertyUsingTypeKey,
                OfferValidityTime = offerDetail.OfferValidityTime,
                PropertyAddress = offerDetail.PropertyAddress,
                ClosingTime = offerDetail.ClosingTime,
                PayOptionTypeKey = offerDetail.PayOptionTypeKey,
                PurchasePrice = offerDetail.PurchasePrice,
                StatusKey = offerDetail.StatusKey,
                BuyerCommissionRate = offerDetail.BuyerCommissionRate,
                Buyer = offerDetail.Buyer != null ? new OfferBuyerModel()
                {
                    Address = offerDetail.Buyer.Address,
                    Email = offerDetail.Buyer.Email,
                    FirstName = offerDetail.Buyer.FirstName,
                    LastName = offerDetail.Buyer.LastName,
                    PhoneNumber = offerDetail.Buyer.PhoneNumber,
                    SignatureAt = offerDetail.Buyer.SignatureDate,
                    SignatureImage = offerDetail.Buyer.SignatureBase64,
                    WillBuyWithSomeoneElse = offerDetail.CoBuyer != null
                } : null,
                CoBuyer = offerDetail.CoBuyer != null ? new OfferCoBuyerModel()
                {
                    Address = offerDetail.CoBuyer.Address,
                    Email = offerDetail.CoBuyer.Email,
                    FirstName = offerDetail.CoBuyer.FirstName,
                    LastName = offerDetail.CoBuyer.LastName,
                    PhoneNumber = offerDetail.CoBuyer.PhoneNumber,
                    IsSameAddressWithBuyer = offerDetail.CoBuyer.IsSameAddressWithBuyer ?? false
                } : null,
                EscalationClause = offerDetail.EscalationClause != null ? new OfferEscalationClauseModel()
                {
                    IncrementAmount = offerDetail.EscalationClause.IncrementAmount,
                    IsSelect = offerDetail.EscalationClause.IsActive,
                    MaximumOfferPrice = offerDetail.EscalationClause.MaximumOfferPrice,
                } : null,
                PSSignDate = offerDetail.PSSignDate,
                ReferralSourceTypeKey = offerDetail.ReferralSource?.SourceKey,
                ReferralOtherText = offerDetail.ReferralSource?.OtherText,
                CurrentStep = offerDetail.CurrentStep,
                IsFirstOffer = IsFirstOffer(offerDetail)
            };

            dto = GetContingencies(offerDetail, dto);
            dto = GetDocuments(offerDetail, dto);

            return DefaultResponse<GetDetailDto>.Successful(dto);
        }

        private bool IsFirstOffer(Domain.Entities.Offers.Offer offer)
        {
            return offer.Documents.Any(a => a.TypeKey == DocumentTypeKeyModel.MADocument && a.IsActive);
        }

        private GetDetailDto GetDocuments(Domain.Entities.Offers.Offer offerDetail, GetDetailDto model)
        {
            if (offerDetail.Documents.Any(a => a.TypeKey == DocumentTypeKeyModel.PreApproval))
            {
                model.PreApprovalDocuments = offerDetail.Documents.Where(a => a.TypeKey == DocumentTypeKeyModel.PreApproval).Select(a => new OfferDocumentModel()
                {
                    ContentType = a.Document.ContentType,
                    FileName = a.Document.FileName,
                    DocumentId = EncryptDecryptHelper.Encrypt(a.UserDocumentId),
                    Id = EncryptDecryptHelper.Encrypt(a.Id),
                    File = a.Document.File
                }).ToList();
            }

            if (offerDetail.Documents.Any(a => a.TypeKey == DocumentTypeKeyModel.CheckDocument))
            {
                model.CheckDocuments = offerDetail.Documents.Where(a => a.TypeKey == DocumentTypeKeyModel.CheckDocument).Select(a => new OfferDocumentModel()
                {
                    ContentType = a.Document.ContentType,
                    FileName = a.Document.FileName,
                    DocumentId = EncryptDecryptHelper.Encrypt(a.UserDocumentId),
                    Id = EncryptDecryptHelper.Encrypt(a.Id),
                    File = a.Document.File
                }).ToList();
            }

            return model;
        }

        private GetDetailDto GetContingencies(Domain.Entities.Offers.Offer offer, GetDetailDto model)
        {
            var otherContingency = offer?.Contingencies?.FirstOrDefault(c => c.TypeKey == ContingencyTypeKeyModel.Other);
            var leadPaintContingency = offer?.Contingencies?.FirstOrDefault(c => c.TypeKey == ContingencyTypeKeyModel.LeadPaint);
            var pestContingency = offer?.Contingencies?.FirstOrDefault(c => c.TypeKey == ContingencyTypeKeyModel.PEST);
            var radonContingency = offer?.Contingencies?.FirstOrDefault(c => c.TypeKey == ContingencyTypeKeyModel.Radon);
            var inspectionContingency = offer?.Contingencies?.FirstOrDefault(c => c.TypeKey == ContingencyTypeKeyModel.Inspection);
            var mortgageContingency = offer?.Contingencies?.FirstOrDefault(c => c.TypeKey == ContingencyTypeKeyModel.Mortgage);

            model.ContingencyData = new OfferContingencyModel();

            if (otherContingency != null)
                model.ContingencyData.CustomContingency = new OfferOtherContingency
                {
                    IsSelect = otherContingency.IsSelect,
                    Address = offerService.GetParam(otherContingency, OfferContingencyParameterTypeKeyModel.Address)
                };

            if (leadPaintContingency != null)
                model.ContingencyData.LeadPaint = new OfferLeadPaintContingency()
                {
                    IsSelect = leadPaintContingency.IsSelect
                };

            if (pestContingency != null)
                model.ContingencyData.Pest = new OfferContingencyInfoModel
                {
                    IsSelect = pestContingency.IsSelect,
                    FromDate = offerService.GetParamDate(pestContingency, OfferContingencyParameterTypeKeyModel.FromDate),
                    ToDate = offerService.GetParamDate(pestContingency, OfferContingencyParameterTypeKeyModel.ToDate)
                };

            if (inspectionContingency != null)
                model.ContingencyData.Inspection = new OfferInspectionContingency
                {
                    IsSelect = inspectionContingency.IsSelect,
                    FromDate = offerService.GetParamDate(inspectionContingency, OfferContingencyParameterTypeKeyModel.FromDate),
                    ToDate = offerService.GetParamDate(inspectionContingency, OfferContingencyParameterTypeKeyModel.ToDate),
                    IsDefectAllowance = offerService.GetParamBool(inspectionContingency, OfferContingencyParameterTypeKeyModel.IsDefectAllowance),
                    DefectAllowance = offerService.GetParamDecimal(inspectionContingency, OfferContingencyParameterTypeKeyModel.DefectAllowance)
                };

            if (mortgageContingency != null)
                model.ContingencyData.Mortgage = new OfferContingencyInfoModel
                {
                    IsSelect = mortgageContingency.IsSelect,
                    FromDate = offerService.GetParamDate(mortgageContingency, OfferContingencyParameterTypeKeyModel.FromDate),
                    ToDate = offerService.GetParamDate(mortgageContingency, OfferContingencyParameterTypeKeyModel.ToDate)
                };

            if (radonContingency != null)
                model.ContingencyData.Radon = new OfferContingencyInfoModel
                {
                    IsSelect = radonContingency.IsSelect,
                    FromDate = offerService.GetParamDate(radonContingency, OfferContingencyParameterTypeKeyModel.FromDate),
                    ToDate = offerService.GetParamDate(radonContingency, OfferContingencyParameterTypeKeyModel.ToDate)
                };

            return model;
        }
    }
}
