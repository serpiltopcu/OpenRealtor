using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Dto;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Application.Methods.Command.Offer.UpdateOffer;
using OpenRealtor.Domain.Entities.Offers;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Dto.UsertModels;
using Shared.Helper;
using Shared.Interfaces;
using Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Services
{
    public class OfferService(ICurrentUserService currentUserService, IOpenRealtorContext context) : IOfferService
    {
        private readonly long _userId = currentUserService.GetUserId();
        private readonly DateTime _sysdate = DateTime.UtcNow;
        public async Task<DefaultResponse> UpdateOffer(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken, int? currentStep = null )
        {
            offer.PropertyAddress = request.PropertyAddress;
            offer.PropertyUsingTypeKey = request.PropertyUsingTypeKey;
            offer.PurchasePrice = request.PurchasePrice;
            offer.OfferValidityDate = request.OfferValidityDate.ConvertStringToDatetime();
            offer.PayOptionTypeKey = request.PayOptionTypeKey;
            offer.DownPayment = request.DownPayment;
            offer.InitialDeposit = request.InitialDeposit;
            offer.AdditionalDeposit = request.AdditionalDeposit;
            offer.PSSignDate = request.PSSignDate.ConvertStringToDatetime();
            offer.ClosingDate = request.ClosingDate.ConvertStringToDatetime();
            offer.DmlUserId = _userId;
            offer.DmlDate = _sysdate;
            offer.DmlType = DmlTypeModel.Update;
            offer.CurrentStep = currentStep ?? 0;

            await context.OfferLogs.AddAsync(Offer.AddLog(offer), cancellationToken);

            return DefaultResponse.Successful();

        }

        public async Task<DefaultResponse> UpdateContingency(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken)
        {
            if (request.ContingencyData != null)
            {
                foreach (var item in offer.Contingencies)
                {
                    if (item.TypeKey == ContingencyTypeKeyModel.Other)
                    {
                        item.Address = request.ContingencyData.OtherContingency.Address;
                        item.IsSelect = request.ContingencyData.OtherContingency.IsSelect;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.LeadPaint)
                    {
                        item.IsSelect = request.ContingencyData.LeadPaint.IsSelect;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.PEST)
                    {
                        item.FromDate = request.ContingencyData.Pest.FromDate.ConvertStringToDatetime();
                        item.ToDate = request.ContingencyData.Pest.ToDate.ConvertStringToDatetime();
                        item.IsSelect = request.ContingencyData.Pest.IsSelect;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.Radon)
                    {
                        item.FromDate = request.ContingencyData.Radon.FromDate.ConvertStringToDatetime();
                        item.ToDate = request.ContingencyData.Radon.ToDate.ConvertStringToDatetime();
                        item.IsSelect = request.ContingencyData.Pest.IsSelect;
                    }
                    if (item.TypeKey == ContingencyTypeKeyModel.Inspection)
                    {
                        item.FromDate = request.ContingencyData.Inspection.FromDate.ConvertStringToDatetime();
                        item.ToDate = request.ContingencyData.Inspection.ToDate.ConvertStringToDatetime();
                        item.IsSelect = request.ContingencyData.Inspection.IsSelect;
                        item.DefectAllowance = request.ContingencyData.Inspection.DefectAllowance;
                        item.IsDefectAllowance = request.ContingencyData.Inspection.IsDefectAllowance;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.Mortgage)
                    {
                        item.FromDate = request.ContingencyData.Mortgage.FromDate.ConvertStringToDatetime();
                        item.ToDate = request.ContingencyData.Mortgage.ToDate.ConvertStringToDatetime();
                        item.IsSelect = request.ContingencyData.Mortgage.IsSelect;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.PEST)
                    {
                        item.FromDate = request.ContingencyData.Pest.FromDate.ConvertStringToDatetime();
                        item.ToDate = request.ContingencyData.Pest.ToDate.ConvertStringToDatetime();
                        item.IsSelect = request.ContingencyData.Pest.IsSelect;
                    }
                }
            }
            await context.OfferContingencyLogs.AddRangeAsync(OfferContingency.AddLog(offer.Contingencies), cancellationToken);

            return DefaultResponse.Successful();
        }

        public async Task<DefaultResponse> UpdateEscalationClause(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken)
        {
            if (request.EscalationClause == null || !request.EscalationClause.IsSelect)
            {
                if (offer.EscalationClause != null)
                {
                    offer.EscalationClause.IsActive = false;
                    offer.EscalationClause.DmlDate = _sysdate;
                    offer.EscalationClause.DmlType = DmlTypeModel.Update;
                    offer.EscalationClause.DmlUserId = _userId;
                }
            }
            else
            {
                if (offer.EscalationClause == null)
                {
                    offer.EscalationClause = new EscalationClause()
                    {
                        OfferId = offer.Id,
                        IsActive = true,
                        IncrementAmount = request.EscalationClause.IncrementAmount,
                        MaximumOfferPrice = request.EscalationClause.MaximumOfferPrice
                    };
                }
                else
                {
                    offer.EscalationClause.IncrementAmount = request.EscalationClause.IncrementAmount;
                    offer.EscalationClause.MaximumOfferPrice = request.EscalationClause.MaximumOfferPrice;
                    offer.EscalationClause.DmlDate = _sysdate;
                    offer.EscalationClause.DmlType = DmlTypeModel.Update;
                    offer.EscalationClause.DmlUserId = _userId;
                }
            }

            if (offer.EscalationClause != null)
                await context.EscalationClauseLogs.AddAsync(EscalationClause.AddLog(offer.EscalationClause), cancellationToken);

            return DefaultResponse.Successful();
        }

        public async Task<DefaultResponse> UpdateBuyer(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken)
        {
            if (offer.Buyer == null) offer.Buyer = new Buyer();

            offer.Buyer.FirstName = request.Buyer.FirstName;
            offer.Buyer.LastName = request.Buyer.LastName;
            offer.Buyer.Address = request.Buyer.Address;
            offer.Buyer.Email = request.Buyer.Email;
            offer.Buyer.PhoneNumber = request.Buyer.PhoneNumber;
            offer.Buyer.DmlType = DmlTypeModel.Update;
            offer.Buyer.DmlDate = DateTime.UtcNow;
            offer.Buyer.DmlUserId = _userId;

            if (offer.Buyer.Id == 0)
                await context.SaveChangesAsync(cancellationToken);

            await context.BuyerLogs.AddAsync(Buyer.AddLog(offer.Buyer), cancellationToken);

            return DefaultResponse.Successful();
        }

        public async Task<DefaultResponse> UpdateCoBuyer(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken)
        {
            if (request.Buyer.WillBuyWithSomeoneElse)
            {
                if (offer.CoBuyer == null) offer.CoBuyer = new CoBuyer();

                offer.CoBuyer.Address = request.CoBuyer.Address;
                offer.CoBuyer.Email = request.CoBuyer.Email;
                offer.CoBuyer.FirstName = request.CoBuyer.FirstName;
                offer.CoBuyer.LastName = request.CoBuyer.LastName;
                offer.CoBuyer.PhoneNumber = request.CoBuyer.PhoneNumber;
                offer.CoBuyer.IsSameAddressWithBuyer = request.CoBuyer.IsSameAddressWithBuyer;
                offer.CoBuyer.IsActive = true;

                await context.CoBuyerLogs.AddAsync(CoBuyer.AddLog(offer.CoBuyer), cancellationToken);
            }
            else
            {
                if (offer.CoBuyer != null)
                {
                    offer.CoBuyer.IsActive = false;
                }
            }

            return DefaultResponse.Successful();
        }

        public async Task DeleteDocuments(List<long> documentIds, long offerId, CancellationToken cancellationToken)
        {
            var list = await context.OfferDocuments
                 .Where(a => !documentIds.Contains(a.Id) && a.OfferId == offerId).ToListAsync(cancellationToken);

            list.ForEach(a =>
            {
                a.DmlDate = _sysdate;
                a.DmlType = DmlTypeModel.Delete;
                a.DmlUserId = _userId;
                a.IsActive = false;
            });

            await context.OfferDocumentLogs.AddRangeAsync(OfferDocument.AddLog(list), cancellationToken);
        }

        public async Task<DefaultResponse> AddDocuments(List<UpsertUserDocumentModel> docs, string type, long offerId, CancellationToken cancellationToken)
        {

            if (docs != null && docs.Count > 0)
            {
                var datas = await AddUserDocument(docs, type, cancellationToken);
                await AddDocument(datas, type, offerId, cancellationToken);
            }

            return DefaultResponse.Successful();
        }

        private async Task<List<UserDocument>> AddUserDocument(List<UpsertUserDocumentModel> docs, string type, CancellationToken cancellationToken)
        {
            var models = docs.Select(item => new Domain.Entities.Users.UserDocument()
            {
                DocumentTypeKey = type,
                FileName = item.FileName,
                ContentType = item.ContentType,
                File = item.File,
                CreatedByUserId = _userId,
                CreatedDate = _sysdate,
                IsActive = true,
                UserId = _userId
            });

            await context.UserDocuments.AddRangeAsync(models, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            await context.UserDocumentLogs.AddRangeAsync(UserDocument.AddLog(models), cancellationToken);

            return models.ToList();
        }

        public async Task AddDocument(List<UserDocument> docs, string type, long offerId, CancellationToken cancellationToken)
        {
            var models = docs.Select(a => new Domain.Entities.Offers.OfferDocument()
            {
                OfferId = offerId,
                UserDocumentId = a.Id,
                TypeKey = type,
                CreatedByUserId = _userId,
                CreatedDate = _sysdate,
                IsActive = true,
            });

            await context.OfferDocuments.AddRangeAsync(models, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            await context.OfferDocumentLogs.AddRangeAsync(OfferDocument.AddLog(models), cancellationToken);
        }
    }
}
