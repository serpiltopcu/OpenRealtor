using Azure.Core;
using MediatR;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Dto;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Application.Methods.Command.Offer.AddPdfDocument;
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
    public class OfferService(ICurrentUserService currentUserService, IOpenRealtorContext context, IMailService mailService) : IOfferService
    {
        private readonly long _userId = currentUserService.GetUserId();
        private readonly DateTime _sysdate = DateTime.UtcNow;
        public async Task<DefaultResponse> UpdateOffer(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken, int? currentStep = null)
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

        public async Task<DefaultResponse> UpdateDocument(Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken)
        {
            var checkTableIds = request.CheckDocuments != null ? request.CheckDocuments.Where(a => !a.Id.IsNullOrEmpty()).Select(a => a.Id).ToList() : [];
            var preApprovalTableIds = request.PreApprovalDocuments != null ? request.PreApprovalDocuments.Where(a => !a.Id.IsNullOrEmpty()).Select(a => a.Id).ToList() : [];

            var allTableIds = checkTableIds
                .Concat(preApprovalTableIds)
                .ToList() ?? [];

            await DeleteDocuments(allTableIds, offer.Id, cancellationToken);

            if (request.PreApprovalDocuments != null)
                await AddDocuments(request.PreApprovalDocuments.Where(a => a.Id.IsNullOrEmpty()).Select(a => a.DocumentId).ToList(), DocumentTypeKeyModel.PreApproval, offer.Id, cancellationToken);

            if (request.CheckDocuments != null)
                await AddDocuments(request.CheckDocuments.Where(a => a.Id.IsNullOrEmpty()).Select(a => a.DocumentId).ToList(), DocumentTypeKeyModel.CheckDocument, offer.Id, cancellationToken);

            return DefaultResponse.Successful();
        }

        public async Task UpdatePdfAttachment(byte[] pdf, long offerId, CancellationToken cancellationToken)
        {
            var data = await context.OfferDocuments
                .Include(a => a.Document)
                .FirstOrDefaultAsync(a => a.OfferId == offerId && a.TypeKey == DocumentTypeKeyModel.BuyerPdfDocument, cancellationToken);
            if (data == null)
            {
                var userDocument = await AddPdfDocument(pdf, EncryptDecryptHelper.Encrypt(offerId), DocumentTypeKeyModel.BuyerPdfDocument, cancellationToken);

                var doc = new Domain.Entities.Offers.OfferDocument()
                {
                    OfferId = offerId,
                    UserDocumentId = userDocument.Result,
                    CreatedByUserId = _userId,
                    CreatedDate = DateTime.Now,
                    DmlType = DmlTypeModel.Insert,
                    TypeKey = DocumentTypeKeyModel.BuyerPdfDocument
                };
                await context.OfferDocuments.AddAsync(doc, cancellationToken);

                await context.SaveChangesAsync(cancellationToken);

                data = doc;

            }
            else
            {
                data.Document.File = pdf;
                data.Document.DmlDate = DateTime.UtcNow;
                data.DmlDate = DateTime.UtcNow;
            }

            await context.OfferDocumentLogs.AddAsync(OfferDocument.AddLog(data), cancellationToken);
        }

        public async Task<DefaultResponse<long>> AddPdfDocument(byte[] file, string offerId, string typeKey, CancellationToken cancellationToken)
        {
            var newDoc = new UserDocument()
            {
                ContentType = "application/pdf",
                CreatedByUserId = _userId,
                File = file,
                FileName = $"offer-{offerId}",
                DocumentTypeKey = typeKey,
                CreatedDate = DateTime.Now,
                DmlType = DmlTypeModel.Insert,
                IsActive = true,
                UserId = _userId
            };

            await context.UserDocuments.AddAsync(newDoc, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            await context.UserDocumentLogs.AddAsync(UserDocument.AddLog(newDoc), cancellationToken);


            return DefaultResponse<long>.Successful(newDoc.Id);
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

        public async Task DeleteDocuments(List<string> documentIds, long offerId, CancellationToken cancellationToken)
        {
            var list = await context.OfferDocuments
                 .Where(a => !documentIds.Select(x => EncryptDecryptHelper.Decrypt(x)).Contains(a.Id) && a.OfferId == offerId).ToListAsync(cancellationToken);

            list.ForEach(a =>
            {
                a.DmlDate = _sysdate;
                a.DmlType = DmlTypeModel.Delete;
                a.DmlUserId = _userId;
                a.IsActive = false;
            });

            await context.OfferDocumentLogs.AddRangeAsync(OfferDocument.AddLog(list), cancellationToken);
        }

        public List<long> GetNewDocumentIds(List<long> totalDocumentIds, string type, Offer offer)
        {
            return totalDocumentIds.Where(a => !offer.Documents.Any(x => x.TypeKey == type && x.UserDocumentId == a)).Select(a => a).ToList();
        }

        public async Task<DefaultResponse> AddDocuments(List<UpsertUserDocumentModel> docs, string type, long offerId, CancellationToken cancellationToken)
        {

            if (docs != null && docs.Count > 0)
            {
                await AddDocuments(docs.Select(a => a.DocumentId).ToList(), type, offerId, cancellationToken);
            }

            return DefaultResponse.Successful();
        }

        public async Task AddDocuments(List<string> docIds, string type, long offerId, CancellationToken cancellationToken)
        {
            var models = docIds.Select(a => new Domain.Entities.Offers.OfferDocument()
            {
                OfferId = offerId,
                UserDocumentId = EncryptDecryptHelper.Decrypt(a).Value,
                TypeKey = type,
                CreatedByUserId = _userId,
                CreatedDate = _sysdate,
                IsActive = true,
            });

            await context.OfferDocuments.AddRangeAsync(models, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            await context.OfferDocumentLogs.AddRangeAsync(OfferDocument.AddLog(models), cancellationToken);
        }


        public async Task AddPdfMail(SendMailQueryModel data, CancellationToken cancellationToken)
        {
            string template;
            string subject;
            switch (data.EmailType)
            {
                case EmailTypeModel.PdfSender:
                    template = await mailService.GetPdfSenderEmailBody(data.Buyer.Name, cancellationToken);

                    subject = mailService.GetSubjectTitle(EmailTypeModel.PdfSender, data.Date);
                    await mailService.SendMail(data.Buyer.Email, subject, template, data.Pdf);
                    break;
                case EmailTypeModel.PdfReceive:
                    template = await mailService.GetPdfReceiveEmailBody(data.Buyer.Name, cancellationToken);

                    subject = mailService.GetSubjectTitle(EmailTypeModel.PdfReceive, data.Date);
                    await mailService.SendMail(null, subject, template, data.Pdf);
                    break;

                case EmailTypeModel.PdfCoBuyerNeedSign:
                    template = await mailService.GetPdfCoBuyerNeedSignEmailBody(data.CoBuyer.Name, data.OfferId, cancellationToken);

                    subject = mailService.GetSubjectTitle(EmailTypeModel.PdfCoBuyerNeedSign, data.Date);
                    await mailService.SendMail(data.CoBuyer.Email, subject, template, data.Pdf);
                    break;

                case EmailTypeModel.CompletedPdfSender:
                    template = await mailService.GetCompletedPdfSenderEmailBody(data.CoBuyer.Name, cancellationToken);

                    subject = mailService.GetSubjectTitle(EmailTypeModel.CompletedPdfSender, data.Date);
                    await mailService.SendMail(data.Buyer.Email, subject, template, data.Pdf);
                    await mailService.SendMail(null, subject, template, data.Pdf);
                    break;

                case EmailTypeModel.PdfCoBuyerSender:
                    template = await mailService.GetPdfCoBuyerEmailBody(data.CoBuyer.Name, cancellationToken);

                    subject = mailService.GetSubjectTitle(EmailTypeModel.PdfCoBuyerSender, data.Date);
                    await mailService.SendMail(data.CoBuyer.Email, subject, template, data.Pdf);
                    break;
                default:
                    break;
            }

        }

    }
}
