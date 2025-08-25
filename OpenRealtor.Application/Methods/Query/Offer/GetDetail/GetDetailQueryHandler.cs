using MediatR;
using Microsoft.EntityFrameworkCore;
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
    public class GetDetailQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<GetDetailQuery, DefaultResponse<GetDetailDto>>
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

            if (IsCoBuyer(offerDetail.CoBuyer?.Email))
                return DefaultResponse<GetDetailDto>.Failure("YouAreNotAuthorizedToViewThisOffer");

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
                CurrentStep = offerDetail.CurrentStep
            };

            dto = GetContingencies(offerDetail, dto);
            dto = GetDocuments(offerDetail, dto);

            return DefaultResponse<GetDetailDto>.Successful(dto);
        }

        private bool IsCoBuyer(string coBuyerEmail)
        {
            return coBuyerEmail == context.Users.FirstOrDefault(a => a.Id == currentUserService.GetUserId())?.Email;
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
                }).ToList();
            }

            return model;
        }

        private GetDetailDto GetContingencies(Domain.Entities.Offers.Offer offerDetail, GetDetailDto model)
        {
            var otherContingency = offerDetail.Contingencies.FirstOrDefault(a => a.TypeKey == ContingencyTypeKeyModel.Other);
            var pestContingency = offerDetail.Contingencies.FirstOrDefault(a => a.TypeKey == ContingencyTypeKeyModel.PEST);
            var leadPaintContingency = offerDetail.Contingencies.FirstOrDefault(a => a.TypeKey == ContingencyTypeKeyModel.LeadPaint);
            var radonContingency = offerDetail.Contingencies.FirstOrDefault(a => a.TypeKey == ContingencyTypeKeyModel.Radon);
            var inspectionContingency = offerDetail.Contingencies.FirstOrDefault(a => a.TypeKey == ContingencyTypeKeyModel.Inspection);
            var mortgageContingency = offerDetail.Contingencies.FirstOrDefault(a => a.TypeKey == ContingencyTypeKeyModel.Mortgage);

            model.ContingencyData = new OfferContingencyModel();

            if (otherContingency != null)
                model.ContingencyData.CustomContingency = new OfferOtherContingency()
                {
                    Address = otherContingency.Address,
                    IsSelect = otherContingency.IsSelect,
                };

            if (leadPaintContingency != null)
                model.ContingencyData.LeadPaint = new OfferLeadPaintContingency()
                {
                    IsSelect = leadPaintContingency.IsSelect
                };

            if (radonContingency != null)
                model.ContingencyData.Radon = new OfferContingencyInfoModel()
                {
                    IsSelect = radonContingency.IsSelect,
                    FromDate = radonContingency.FromDate,
                    ToDate = radonContingency.ToDate
                };

            if (inspectionContingency != null)
                model.ContingencyData.Inspection = new OfferInspectionContingency()
                {
                    ToDate = inspectionContingency.ToDate,
                    IsDefectAllowance = inspectionContingency.IsDefectAllowance,
                    DefectAllowance = inspectionContingency?.DefectAllowance,
                    FromDate = inspectionContingency?.FromDate,
                    IsSelect = inspectionContingency.IsSelect
                };

            if (mortgageContingency != null)
                model.ContingencyData.Mortgage = new OfferContingencyInfoModel()
                {
                    FromDate = mortgageContingency.FromDate,
                    IsSelect = mortgageContingency.IsSelect,
                    ToDate = mortgageContingency.ToDate
                };

            return model;
        }
    }
}
