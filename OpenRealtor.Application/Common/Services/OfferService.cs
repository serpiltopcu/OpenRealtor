using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Dto;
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
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Services
{
    public class OfferService(ICurrentUserService currentUserService, IOpenRealtorContext context, IMailService mailService) : IOfferService
    {
        private readonly long _userId = currentUserService.GetUserId();

        public async Task<DefaultResponse> UpdateOffer(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken, int? currentStep = null)
        {
            var now = DateTime.UtcNow;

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
            offer.DmlDate = now;
            offer.DmlType = DmlTypeModel.Update;
            offer.CurrentStep = currentStep ?? 0;

            await context.OfferLogs.AddAsync(Offer.AddLog(offer), cancellationToken);

            return DefaultResponse.Successful();
        }

        public async Task<DefaultResponse> UpdateContingency(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken)
        {
            if (request.ContingencyData != null)
            {
                if (offer.Contingencies != null && offer.Contingencies.Count > 0)
                {
                    foreach (var item in offer.Contingencies)
                    {
                        switch (item.TypeKey)
                        {
                            case ContingencyTypeKeyModel.Other:
                                item.Address = request.ContingencyData.OtherContingency.Address;
                                item.IsSelect = request.ContingencyData.OtherContingency.IsSelect;
                                break;

                            case ContingencyTypeKeyModel.LeadPaint:
                                item.IsSelect = request.ContingencyData.LeadPaint.IsSelect;
                                break;

                            case ContingencyTypeKeyModel.PEST:
                                item.FromDate = request.ContingencyData.Pest.FromDate.ConvertStringToDatetime();
                                item.ToDate = request.ContingencyData.Pest.ToDate.ConvertStringToDatetime();
                                item.IsSelect = request.ContingencyData.Pest.IsSelect;
                                break;

                            case ContingencyTypeKeyModel.Radon:
                                item.FromDate = request.ContingencyData.Radon.FromDate.ConvertStringToDatetime();
                                item.ToDate = request.ContingencyData.Radon.ToDate.ConvertStringToDatetime();
                                item.IsSelect = request.ContingencyData.Radon.IsSelect; // düzeltildi
                                break;

                            case ContingencyTypeKeyModel.Inspection:
                                item.FromDate = request.ContingencyData.Inspection.FromDate.ConvertStringToDatetime();
                                item.ToDate = request.ContingencyData.Inspection.ToDate.ConvertStringToDatetime();
                                item.IsSelect = request.ContingencyData.Inspection.IsSelect;
                                item.DefectAllowance = request.ContingencyData.Inspection.DefectAllowance;
                                item.IsDefectAllowance = request.ContingencyData.Inspection.IsDefectAllowance;
                                break;

                            case ContingencyTypeKeyModel.Mortgage:
                                item.FromDate = request.ContingencyData.Mortgage.FromDate.ConvertStringToDatetime();
                                item.ToDate = request.ContingencyData.Mortgage.ToDate.ConvertStringToDatetime();
                                item.IsSelect = request.ContingencyData.Mortgage.IsSelect;
                                break;
                        }
                    }
                }
                else
                {
                    await AddContingency(new AddOfferCommand
                    {
                        ContingencyData = request.ContingencyData
                    }, offer, cancellationToken);
                }
            }

            await context.OfferContingencyLogs.AddRangeAsync(OfferContingency.AddLog(offer.Contingencies), cancellationToken);

            return DefaultResponse.Successful();
        }

        public async Task<Domain.Entities.Offers.Offer> AddContingency(AddOfferCommand request, Domain.Entities.Offers.Offer dto, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            dto.Contingencies ??= new List<Domain.Entities.Offers.OfferContingency>();

            if (request.ContingencyData != null)
            {
                if (request.ContingencyData.OtherContingency.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency
                    {
                        Address = request.ContingencyData.OtherContingency.Address,
                        IsSelect = request.ContingencyData.OtherContingency.IsSelect,
                        TypeKey = ContingencyTypeKeyModel.Other,
                        CreatedByUserId = _userId,
                        CreatedDate = now,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending,
                        IsActive = true
                    });

                if (request.ContingencyData.LeadPaint.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency
                    {
                        IsSelect = request.ContingencyData.LeadPaint.IsSelect,
                        TypeKey = ContingencyTypeKeyModel.LeadPaint,
                        CreatedByUserId = _userId,
                        CreatedDate = now,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending,
                        IsActive = true
                    });

                if (request.ContingencyData.Pest.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency
                    {
                        IsSelect = request.ContingencyData.Pest.IsSelect,
                        FromDate = request.ContingencyData.Pest.FromDate.ConvertStringToDatetime(),
                        ToDate = request.ContingencyData.Pest.ToDate.ConvertStringToDatetime(),
                        TypeKey = ContingencyTypeKeyModel.PEST,
                        CreatedByUserId = _userId,
                        CreatedDate = now,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending,
                        IsActive = true
                    });

                if (request.ContingencyData.Radon.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency
                    {
                        IsSelect = request.ContingencyData.Radon.IsSelect,
                        FromDate = request.ContingencyData.Radon.FromDate.ConvertStringToDatetime(),
                        ToDate = request.ContingencyData.Radon.ToDate.ConvertStringToDatetime(),
                        TypeKey = ContingencyTypeKeyModel.Radon,
                        CreatedByUserId = _userId,
                        CreatedDate = now,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending,
                        IsActive = true
                    });

                if (request.ContingencyData.Inspection.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency
                    {
                        IsSelect = request.ContingencyData.Inspection.IsSelect,
                        FromDate = request.ContingencyData.Inspection.FromDate.ConvertStringToDatetime(),
                        ToDate = request.ContingencyData.Inspection.ToDate.ConvertStringToDatetime(),
                        DefectAllowance = request.ContingencyData.Inspection.DefectAllowance,
                        IsDefectAllowance = request.ContingencyData.Inspection.IsDefectAllowance,
                        TypeKey = ContingencyTypeKeyModel.Inspection,
                        CreatedByUserId = _userId,
                        CreatedDate = now,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending,
                        IsActive = true
                    });

                if (request.ContingencyData.Mortgage.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency
                    {
                        IsSelect = request.ContingencyData.Mortgage.IsSelect,
                        FromDate = request.ContingencyData.Mortgage.FromDate.ConvertStringToDatetime(),
                        ToDate = request.ContingencyData.Mortgage.ToDate.ConvertStringToDatetime(),
                        TypeKey = ContingencyTypeKeyModel.Mortgage,
                        CreatedByUserId = _userId,
                        CreatedDate = now,
                        OfferId = dto.Id,
                        StatusKey = OfferTaskStatusKeyModel.Pending,
                        IsActive = true
                    });
            }

            await context.OfferContingencies.AddRangeAsync(dto.Contingencies, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            await context.OfferContingencyLogs.AddRangeAsync(OfferContingency.AddLog(dto.Contingencies), cancellationToken);
            return dto;
        }

        public async Task<DefaultResponse> UpdateEscalationClause(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            if (request.EscalationClause == null || !request.EscalationClause.IsSelect)
            {
                if (offer.EscalationClause != null)
                {
                    offer.EscalationClause.IsActive = false;
                    offer.EscalationClause.DmlDate = now;
                    offer.EscalationClause.DmlType = DmlTypeModel.Update;
                    offer.EscalationClause.DmlUserId = _userId;
                }
            }
            else
            {
                if (offer.EscalationClause == null)
                {
                    offer.EscalationClause = new EscalationClause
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
                    offer.EscalationClause.DmlDate = now;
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
            var now = DateTime.UtcNow;
            if (offer.Buyer == null)
            {
                var buyer = new Buyer
                {
                    FirstName = request.Buyer.FirstName,
                    LastName = request.Buyer.LastName,
                    Address = request.Buyer.Address,
                    Email = request.Buyer.Email,
                    PhoneNumber = request.Buyer.PhoneNumber,
                    CreatedByUserId = _userId,
                    CreatedDate = now,
                    DmlType = DmlTypeModel.Insert,
                    OfferId = offer.Id,
                    IsActive = true
                };

                await context.Buyers.AddAsync(buyer, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                offer.Buyer = buyer;
            }
            else
            {
                offer.Buyer.FirstName = request.Buyer.FirstName;
                offer.Buyer.LastName = request.Buyer.LastName;
                offer.Buyer.Address = request.Buyer.Address;
                offer.Buyer.Email = request.Buyer.Email;
                offer.Buyer.PhoneNumber = request.Buyer.PhoneNumber;
                offer.Buyer.DmlType = DmlTypeModel.Update;
                offer.Buyer.DmlDate = now;
                offer.Buyer.DmlUserId = _userId;

            }

            await context.BuyerLogs.AddAsync(Buyer.AddLog(offer.Buyer), cancellationToken);

            return DefaultResponse.Successful();
        }

        public async Task<DefaultResponse> UpdateDocument(Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken)
        {
            var checkTableIds = request.CheckDocuments?.Where(a => !a.Id.IsNullOrEmpty()).Select(a => a.Id).ToList() ?? [];
            var preApprovalTableIds = request.PreApprovalDocuments?.Where(a => !a.Id.IsNullOrEmpty()).Select(a => a.Id).ToList() ?? [];

            var allTableIds = checkTableIds.Concat(preApprovalTableIds).ToList();

            await DeleteDocuments(allTableIds, offer.Id, cancellationToken);

            if (request.PreApprovalDocuments?.Count > 0)
            {
                foreach (var item in request.PreApprovalDocuments.Where(a => a.DocumentId.IsNullOrEmpty()))
                {
                    var added = await AddUserDocument(item.File, UserDocumentTypeKeyModel.PreApproval, item.ContentType, item.FileName, cancellationToken);
                    item.DocumentId = EncryptDecryptHelper.Encrypt(added.Result);
                }
            }

            if (request.CheckDocuments?.Count > 0)
            {
                foreach (var item in request.CheckDocuments.Where(a => a.DocumentId.IsNullOrEmpty()))
                {
                    var added = await AddUserDocument(item.File, UserDocumentTypeKeyModel.InitialDeposit, item.ContentType, item.FileName, cancellationToken);
                    item.DocumentId = EncryptDecryptHelper.Encrypt(added.Result);
                }
            }

            if (request.PreApprovalDocuments != null)
            {
                var ids = request.PreApprovalDocuments.Where(a => a.Id.IsNullOrEmpty()).Select(a => a.DocumentId).ToList();
                await AddDocuments(ids, DocumentTypeKeyModel.PreApproval, offer.Id, cancellationToken);
            }

            if (request.CheckDocuments != null)
            {
                var ids = request.CheckDocuments.Where(a => a.Id.IsNullOrEmpty()).Select(a => a.DocumentId).ToList();
                await AddDocuments(ids, DocumentTypeKeyModel.CheckDocument, offer.Id, cancellationToken);
            }

            return DefaultResponse.Successful();
        }

        public async Task UpdatePdfAttachment(byte[] pdf, long offerId, string type, string attachmentName, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var data = await context.OfferDocuments
                .Include(a => a.Document)
                .FirstOrDefaultAsync(a => a.OfferId == offerId && a.TypeKey == type, cancellationToken);

            if (data == null)
            {
                var userDocument = await AddPdfDocument(pdf, attachmentName, EncryptDecryptHelper.Encrypt(offerId), type, cancellationToken);

                var doc = new Domain.Entities.Offers.OfferDocument
                {
                    OfferId = offerId,
                    UserDocumentId = userDocument.Result,
                    CreatedByUserId = _userId,
                    CreatedDate = now,
                    DmlType = DmlTypeModel.Insert,
                    TypeKey = type,
                    IsActive = true
                };

                await context.OfferDocuments.AddAsync(doc, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                data = doc;
            }
            else
            {
                if (data.Document != null)
                {
                    data.Document.File = pdf;
                    data.Document.DmlDate = now;
                    data.Document.FileName = attachmentName;
                    data.Document.DmlType = DmlTypeModel.Update;
                    data.Document.DmlUserId = _userId;
                }
                data.DmlDate = now;
                data.DmlType = DmlTypeModel.Update;
                data.DmlUserId = _userId;

                await context.SaveChangesAsync(cancellationToken);
            }

            await context.OfferDocumentLogs.AddAsync(OfferDocument.AddLog(data), cancellationToken);
        }

        public async Task<DefaultResponse<long>> AddPdfDocument(byte[] file, string fileName, string offerId, string typeKey, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;


            var newDoc = new UserDocument
            {
                ContentType = "application/pdf",
                CreatedByUserId = _userId,
                File = file,
                FileName = $"{fileName}",
                DocumentTypeKey = typeKey,
                CreatedDate = now,
                DmlType = DmlTypeModel.Insert,
                IsActive = true,
                UserId = _userId
            };

            await context.UserDocuments.AddAsync(newDoc, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            await context.UserDocumentLogs.AddAsync(UserDocument.AddLog(newDoc), cancellationToken);

            return DefaultResponse<long>.Successful(newDoc.Id);
        }

        public async Task<DefaultResponse<long>> AddUserDocument(byte[] file, string typeKey, string contentTypeKey, string fileName, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var newDoc = new UserDocument
            {
                ContentType = contentTypeKey,
                CreatedByUserId = _userId,
                File = file,
                FileName = fileName,
                DocumentTypeKey = typeKey,
                CreatedDate = now,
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
                if (offer.CoBuyer == null)
                {
                    var coBuyer = new CoBuyer
                    {
                        FirstName = request.CoBuyer.FirstName,
                        LastName = request.CoBuyer.LastName,
                        Address = request.CoBuyer.Address,
                        Email = request.CoBuyer.Email,
                        PhoneNumber = request.CoBuyer.PhoneNumber,
                        IsSameAddressWithBuyer = request.CoBuyer.IsSameAddressWithBuyer,
                        CreatedByUserId = _userId,
                        CreatedDate = DateTime.UtcNow,
                        DmlType = DmlTypeModel.Insert,
                        OfferId = offer.Id,
                        IsActive = true
                    };
                    await context.CoBuyers.AddAsync(coBuyer, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);
                    offer.CoBuyer = coBuyer;
                }
                else
                {
                    offer.CoBuyer.Address = request.CoBuyer.Address;
                    offer.CoBuyer.Email = request.CoBuyer.Email;
                    offer.CoBuyer.FirstName = request.CoBuyer.FirstName;
                    offer.CoBuyer.LastName = request.CoBuyer.LastName;
                    offer.CoBuyer.PhoneNumber = request.CoBuyer.PhoneNumber;
                    offer.CoBuyer.IsSameAddressWithBuyer = request.CoBuyer.IsSameAddressWithBuyer;
                    offer.CoBuyer.IsActive = true;
                }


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
            // documentIds: OfferDocument.Id (encrypted) listesi – tabloda bunlar dışındaki kayıtları pasifleştir.
            var keepIds = documentIds
                .Select(EncryptDecryptHelper.Decrypt)
                .Where(x => x.HasValue)
                .Select(x => x.Value)
                .ToHashSet();

            var list = await context.OfferDocuments
                .Where(a => a.OfferId == offerId && !keepIds.Contains(a.Id))
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;

            foreach (var a in list)
            {
                a.DmlDate = now;
                a.DmlType = DmlTypeModel.Delete;
                a.DmlUserId = _userId;
                a.IsActive = false;
            }

            await context.SaveChangesAsync(cancellationToken);
            await context.OfferDocumentLogs.AddRangeAsync(OfferDocument.AddLog(list), cancellationToken);
        }

        public List<long> GetNewDocumentIds(List<long> totalDocumentIds, string type, Offer offer)
        {
            return totalDocumentIds
                .Where(a => !offer.Documents.Any(x => x.TypeKey == type && x.UserDocumentId == a))
                .ToList();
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
            var now = DateTime.UtcNow;

            var models = docIds.Select(a => new Domain.Entities.Offers.OfferDocument
            {
                OfferId = offerId,
                UserDocumentId = EncryptDecryptHelper.Decrypt(a).GetValueOrDefault(),
                TypeKey = type,
                CreatedByUserId = _userId,
                CreatedDate = now,
                IsActive = true,
                DmlType = DmlTypeModel.Insert
            }).ToList();

            await context.OfferDocuments.AddRangeAsync(models, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            await context.OfferDocumentLogs.AddRangeAsync(OfferDocument.AddLog(models), cancellationToken);
        }

        public async Task AddPdfMail(SendMailQueryModel data, CancellationToken cancellationToken)
        {
            string template;
            string subject;

            long offerId = EncryptDecryptHelper.Decrypt(data.OfferId) ?? 0;
            if (offerId == 0) return;

            var attachments = await context.OfferDocuments
                .Include(a => a.Document)
                .AsNoTracking()
                .Where(a => a.OfferId == offerId && a.IsActive && a.Document.IsActive)
                .ToListAsync(cancellationToken);

            var files = attachments
                .Select(a => new MailAttachmentInfoModel
                {
                    File = a.Document.File,
                    Name = (a.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument || a.TypeKey == DocumentTypeKeyModel.BuyerPdfDocument) ? CreateAttachmentName(data.Buyer.Name, data.Address) : a.Document.FileName,
                    Id = a.UserDocumentId,
                    TypeKey = a.TypeKey
                }).ToList();

            if (files.Exists(f => f.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument))
                files.RemoveAll(f => f.TypeKey == DocumentTypeKeyModel.BuyerPdfDocument);

            switch (data.EmailType)
            {
                case EmailTypeModel.ReceivedBuyer:
                    template = await mailService.GetEmailBody(
                                           EmailTypeModel.ReceivedBuyer, cancellationToken,
                                           new Dictionary<string, string>
                                           {
                                               ["FullName"] = data.Buyer.Name,
                                               ["Address"] = data.Address,
                                               ["Link"] = mailService.GetOfferDetailLink(data.OfferId)
                                           });
                    subject = mailService.GetSubjectTitle(EmailTypeModel.ReceivedBuyer, data.Address, data.Date);
                    await mailService.SendMail([data.Buyer.Email], subject, template, files);
                    break;

                case EmailTypeModel.PdfReceive:
                    template = await mailService.GetEmailBody(
                                           EmailTypeModel.PdfReceive, cancellationToken,
                                           new Dictionary<string, string>
                                           {
                                               ["FullName"] = data.Buyer.Name,
                                               ["Address"] = data.Address
                                           }); subject = mailService.GetSubjectTitle(EmailTypeModel.PdfReceive, data.Address, data.Date);
                    await mailService.SendMail(null, subject, template, files);
                    break;

                case EmailTypeModel.WaitingCoBuyerSignReceivedBuyer:
                    template = await mailService.GetEmailBody(
                                          EmailTypeModel.WaitingCoBuyerSignReceivedBuyer, cancellationToken,
                                          new Dictionary<string, string>
                                          {
                                              ["FullName"] = data.Buyer.Name,
                                              ["Address"] = data.Address,
                                              ["Link"] = mailService.GetOfferPdfLink(data.OfferId)
                                          });
                    subject = mailService.GetSubjectTitle(EmailTypeModel.WaitingCoBuyerSignReceivedBuyer, data.Address, data.Date);
                    await mailService.SendMail([data.Buyer.Email], subject, template, files);
                    break;

                case EmailTypeModel.PdfCoBuyerNeedSign:
                    template = await mailService.GetEmailBody(
                                          EmailTypeModel.PdfCoBuyerNeedSign, cancellationToken,
                                          new Dictionary<string, string>
                                          {
                                              ["FullName"] = data.CoBuyer.Name,
                                              ["Address"] = data.Address,
                                              ["Link"] = mailService.GetOfferDetailLink(data.OfferId)
                                          });
                    subject = mailService.GetSubjectTitle(EmailTypeModel.PdfCoBuyerNeedSign, data.Address, data.Date);
                    await mailService.SendMail([data.CoBuyer.Email], subject, template, files);
                    break;

                case EmailTypeModel.CompletedPdfSender:
                    template = await mailService.GetEmailBody(
                                          EmailTypeModel.CompletedPdfSender, cancellationToken,
                                          new Dictionary<string, string>
                                          {
                                              ["FullName"] = data.Buyer.Name,
                                              ["CoBuyerFullName"] = data.CoBuyer.Name,
                                              ["Address"] = data.Address,
                                              ["Link"] = mailService.GetOfferDetailLink(data.OfferId)
                                          });
                    subject = mailService.GetSubjectTitle(EmailTypeModel.CompletedPdfSender, data.Address, data.Date);
                    await mailService.SendMail([data.Buyer.Email, data.CoBuyer.Email], subject, template, files);
                    break;
                default:
                    break;
            }
        }

        public string CreateAttachmentName(string fullName, string address)
        {
            var namePart = fullName.Replace(" ", "_");
            var addrPart = address[..Math.Min(15, address.Length)].Replace(" ", "_");
            var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
            return $"{namePart}_{addrPart}_{datePart}.pdf";
        }

        public string GetStatus(string key)
        {
            return key switch
            {
                OfferStatusKeyModel.Received => "Received",
                OfferStatusKeyModel.Accepted => "Accepted",
                OfferStatusKeyModel.AcceptedAsBackup => "Accepted As Backup",
                OfferStatusKeyModel.Submitted => "Submitted",
                OfferStatusKeyModel.Rejected => "Rejected",
                OfferStatusKeyModel.CounterOffer => "Counter Offer",
                OfferStatusKeyModel.WaitingCoBuyerSignature => "Waiting Co-Buyer Signature",
                OfferStatusKeyModel.Draft => "Draft",
                _ => "Draft",
            };
        }

        public async Task<DefaultResponse> UpdateUserInfo(dynamic info, CancellationToken ct)
        {
            var user = await context.Users.FirstAsync(a => a.Id == currentUserService.GetUserId(), ct);
            user.Address = info.Address;
            user.Name = info.FirstName;
            user.LastName = info.LastName;
            return DefaultResponse.Successful();
        }
    }
}
