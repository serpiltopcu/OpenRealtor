using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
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
using System.Globalization;

namespace OpenRealtor.Application.Common.Services
{

    public class OfferService(ICurrentUserService currentUserService, IServiceProvider serviceProvider, IOpenRealtorContext context, IMailService mailService) : IOfferService
    {
        private readonly long _userId = currentUserService.GetUserId();
        string S(bool? b) => b.HasValue ? (b.Value ? "true" : "false") : null;
        string S(decimal? d) => d.HasValue ? d.Value.ToString(CultureInfo.InvariantCulture) : null;


        public async Task<DefaultResponse> UpdateOffer(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken, int? currentStep = null)
        {
            var now = DateTime.Now;

            offer.BuyerCommissionRate  = request.BuyerCommissionRate;
            offer.PropertyAddress = request.PropertyAddress;
            offer.PropertyUsingTypeKey = request.PropertyUsingTypeKey;
            offer.PurchasePrice = request.PurchasePrice;
            offer.OfferValidityDate = request.OfferValidityDate.ConvertStringToDateOnly();
            offer.PayOptionTypeKey = request.PayOptionTypeKey;
            offer.DownPayment = request.DownPayment;
            offer.InitialDeposit = request.InitialDeposit;
            offer.AdditionalDeposit = request.AdditionalDeposit;
            offer.PSSignDate = request.PSSignDate.ConvertStringToDateOnly();
            offer.ClosingDate = request.ClosingDate.ConvertStringToDateOnly();
            offer.ClosingTime = request.ClosingTime;
            offer.DmlUserId = _userId;
            offer.DmlDate = now;
            offer.DmlType = DmlTypeModel.Update;
            offer.CurrentStep = currentStep ?? 0;

            await context.OfferLogs.AddAsync(Offer.AddLog(offer), cancellationToken);
            return DefaultResponse.Successful();
        }


        public async Task<DefaultResponse> UpdateContingency(
            Domain.Entities.Offers.Offer offer,
            UpsertOfferCommandModel request,
            CancellationToken cancellationToken)
        {
            if (request.ContingencyData is null)
                return DefaultResponse.Successful();

            var now = DateTime.Now;
            offer.Contingencies ??= new List<Domain.Entities.Offers.OfferContingency>();

            var touchedContingencies = new List<Domain.Entities.Offers.OfferContingency>();
            var touchedDetails = new List<Domain.Entities.Offers.OfferContingencyDetail>();


            async Task<Domain.Entities.Offers.OfferContingency> GetOrCreateAsync(string typeKey, bool? isSelect)
            {
                var oc = offer.Contingencies.FirstOrDefault(x => x.TypeKey == typeKey);
                if (oc == null)
                {
                    oc = new Domain.Entities.Offers.OfferContingency
                    {
                        OfferId = offer.Id,
                        TypeKey = typeKey,
                        IsSelect = isSelect ?? false,
                        IsActive = true,
                        CreatedByUserId = _userId,
                        CreatedDate = now
                    };
                    await context.OfferContingencies.AddAsync(oc, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);

                    offer.Contingencies.Add(oc);
                }
                else if (isSelect.HasValue)
                {
                    oc.IsSelect = isSelect.Value;
                    oc.DmlUserId = _userId;
                    oc.DmlDate = now;
                }

                touchedContingencies.Add(oc);
                return oc;
            }

            async Task UpsertDetailAsync(long ocId, string key, string value, int order, DateTime? actionDate = null)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return;

                var existing = await context.OfferContingencyDetails
                    .Where(d => d.OfferContingencyId == ocId && d.ParameterTypeKey == key && d.IsActive)
                    .OrderByDescending(d => d.CreatedDate)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existing == null)
                {
                    var d = new Domain.Entities.Offers.OfferContingencyDetail
                    {
                        OfferContingencyId = ocId,
                        ParameterTypeKey = key,
                        ParameterValue = value,
                        CreatedByUserId = _userId,
                        CreatedDate = now,
                        IsActive = true,
                        StatusKey = OfferTaskStatusKeyModel.NotStarted,
                        DmlType = DmlTypeModel.Insert,
Order = order,  
ActionDate = actionDate
                    };
                    await context.OfferContingencyDetails.AddAsync(d, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);
                    touchedDetails.Add(d);
                }
                else if (!string.Equals(existing.ParameterValue, value, StringComparison.Ordinal))
                {
                    existing.ParameterValue = value;
                    existing.ActionDate = actionDate;
                    existing.DmlUserId = _userId;
                    existing.DmlDate = now;
                    existing.DmlType = DmlTypeModel.Update;
                    touchedDetails.Add(existing);
                }
            }

            async Task DeactivateDetailsIfNotSelectedAsync(long ocId, bool isSelect)
            {
                if (isSelect) return;

                var actives = await context.OfferContingencyDetails
                    .Where(d => d.OfferContingencyId == ocId && d.IsActive)
                    .ToListAsync(cancellationToken);

                foreach (var d in actives)
                {
                    d.IsActive = false;
                    d.DmlUserId = _userId;
                    d.DmlDate = now;
                    d.DmlType = DmlTypeModel.Update;
                    touchedDetails.Add(d);
                }
            }

                if (request.ContingencyData.OtherContingency is not null && request.ContingencyData.OtherContingency.IsSelect)
            {
                    var oc = await GetOrCreateAsync(ContingencyTypeKeyModel.Other, request.ContingencyData.OtherContingency.IsSelect);
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.Address,
                        request.ContingencyData.OtherContingency.Address, 0);
                    await DeactivateDetailsIfNotSelectedAsync(oc.Id, oc.IsSelect);
                }

                if (request.ContingencyData.LeadPaint is not null && request.ContingencyData.LeadPaint.IsSelect)
            {
                    var oc = await GetOrCreateAsync(ContingencyTypeKeyModel.LeadPaint, request.ContingencyData.LeadPaint.IsSelect);
                    await DeactivateDetailsIfNotSelectedAsync(oc.Id, oc.IsSelect);
                }

                if (request.ContingencyData.Pest is not null && request.ContingencyData.Pest.IsSelect)
                {
                    var oc = await GetOrCreateAsync(ContingencyTypeKeyModel.PEST, request.ContingencyData.Pest.IsSelect);
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.FromDate, request.ContingencyData.Pest.FromDate, 4);
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.ToDate, request.ContingencyData.Pest.ToDate, 7, request.ContingencyData.Pest.FromDate.ConvertStringToDatetime());
                    await DeactivateDetailsIfNotSelectedAsync(oc.Id, oc.IsSelect);
                }

                if (request.ContingencyData.Radon is not null && request.ContingencyData.Radon.IsSelect)
                {
                    var oc = await GetOrCreateAsync(ContingencyTypeKeyModel.Radon, request.ContingencyData.Radon.IsSelect);
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.FromDate, request.ContingencyData.Radon.FromDate, 5);
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.ToDate, request.ContingencyData.Radon.ToDate, 8, request.ContingencyData.Radon.FromDate.ConvertStringToDatetime());
                    await DeactivateDetailsIfNotSelectedAsync(oc.Id, oc.IsSelect);
                }

                if (request.ContingencyData.Inspection is not null && request.ContingencyData.Inspection.IsSelect)
                {
                    var oc = await GetOrCreateAsync(ContingencyTypeKeyModel.Inspection, request.ContingencyData.Inspection.IsSelect);
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.FromDate, request.ContingencyData.Inspection.FromDate, 3);
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.ToDate, request.ContingencyData.Inspection.ToDate,6, request.ContingencyData.Inspection.FromDate.ConvertStringToDatetime());

                await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.IsDefectAllowance, S(request.ContingencyData.Inspection.IsDefectAllowance), 0);
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.DefectAllowance, S(request.ContingencyData.Inspection.DefectAllowance),0);
                    await DeactivateDetailsIfNotSelectedAsync(oc.Id, oc.IsSelect);
                }

                if (request.ContingencyData.Mortgage is not null && request.ContingencyData.Mortgage.IsSelect)
                {
                    var oc = await GetOrCreateAsync(ContingencyTypeKeyModel.Mortgage, request.ContingencyData.Mortgage.IsSelect);
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.FromDate, request.ContingencyData.Mortgage.FromDate, 11, ShiftBusinessDays(request.PSSignDate.ConvertStringToDatetime().Value, 1));
                    await UpsertDetailAsync(oc.Id, OfferContingencyParameterTypeKeyModel.ToDate, request.ContingencyData.Mortgage.ToDate, 12, ShiftBusinessDays(request.ContingencyData.Mortgage.FromDate.ConvertStringToDatetime().Value, 1));

                await DeactivateDetailsIfNotSelectedAsync(oc.Id, oc.IsSelect);
                }

                await context.SaveChangesAsync(cancellationToken);

                if (touchedContingencies.Count > 0)
                    await context.OfferContingencyLogs.AddRangeAsync(
                        OfferContingency.AddLog(touchedContingencies), cancellationToken);

                if (touchedDetails.Count > 0)
                    await context.OfferContingencyDetailLogs.AddRangeAsync(
                        OfferContingencyDetail.AddLog(touchedDetails), cancellationToken);

                await context.SaveChangesAsync(cancellationToken);

                return DefaultResponse.Successful();
         
        }


        public async Task<Domain.Entities.Offers.Offer> AddContingency(
        AddOfferCommand request,
        Domain.Entities.Offers.Offer dto,
        CancellationToken cancellationToken)
        {
            var now = DateTime.Now;
            dto.Contingencies ??= new List<Domain.Entities.Offers.OfferContingency>();
            if (request.ContingencyData is null) return dto;

            var contingenciesToAdd = new List<Domain.Entities.Offers.OfferContingency>();
            var detailsToAdd = new List<Domain.Entities.Offers.OfferContingencyDetail>();

            Domain.Entities.Offers.OfferContingency NewCont(bool isSelect, string typeKey) => new()
            {
                IsSelect = isSelect,
                TypeKey = typeKey,
                CreatedByUserId = _userId,
                CreatedDate = now,
                OfferId = dto.Id,
                IsActive = true
            };

            void AddDetail(long ocId, string key, string val, int order, DateTime? actionDate = null)
            {
                if (string.IsNullOrWhiteSpace(val)) return;
                detailsToAdd.Add(new Domain.Entities.Offers.OfferContingencyDetail
                {
                    OfferContingencyId = ocId,
                    ParameterTypeKey = key,
                    ParameterValue = val,
                    CreatedByUserId = _userId,
                    CreatedDate = now,
                    IsActive = true,
                    StatusKey = OfferTaskStatusKeyModel.NotStarted,
                    DmlType = DmlTypeModel.Insert,
                    Order = order,
                    ActionDate = actionDate
                });
            }


            if (request.ContingencyData.OtherContingency?.IsSelect == true)
            {
                var oc = NewCont(true, ContingencyTypeKeyModel.Other);
                contingenciesToAdd.Add(oc);
                dto.Contingencies.Add(oc);
            }

            if (request.ContingencyData.LeadPaint?.IsSelect == true)
            {
                var oc = NewCont(true, ContingencyTypeKeyModel.LeadPaint);
                contingenciesToAdd.Add(oc);
                dto.Contingencies.Add(oc);
            }

            if (request.ContingencyData.Pest?.IsSelect == true)
            {
                var oc = NewCont(true, ContingencyTypeKeyModel.PEST);
                contingenciesToAdd.Add(oc);
                dto.Contingencies.Add(oc);
            }

            if (request.ContingencyData.Radon?.IsSelect == true)
            {
                var oc = NewCont(true, ContingencyTypeKeyModel.Radon);
                contingenciesToAdd.Add(oc);
                dto.Contingencies.Add(oc);
            }

            if (request.ContingencyData.Inspection?.IsSelect == true)
            {
                var oc = NewCont(true, ContingencyTypeKeyModel.Inspection);
                contingenciesToAdd.Add(oc);
                dto.Contingencies.Add(oc);
            }

            if (request.ContingencyData.Mortgage?.IsSelect == true)
            {
                var oc = NewCont(true, ContingencyTypeKeyModel.Mortgage);
                contingenciesToAdd.Add(oc);
                dto.Contingencies.Add(oc);
            }

            if (contingenciesToAdd.Count > 0)
            {
                await context.OfferContingencies.AddRangeAsync(contingenciesToAdd, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }

            if (request.ContingencyData.OtherContingency?.IsSelect == true)
            {
                var ocId = contingenciesToAdd.First(c => c.TypeKey == ContingencyTypeKeyModel.Other).Id;
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.Address, request.ContingencyData.OtherContingency.Address, 0);
            }

            if (request.ContingencyData.Pest?.IsSelect == true)
            {
                var ocId = contingenciesToAdd.First(c => c.TypeKey == ContingencyTypeKeyModel.PEST).Id;
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.FromDate, request.ContingencyData.Pest.FromDate, 4);
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.ToDate, request.ContingencyData.Pest.ToDate, 7, request.ContingencyData.Pest.FromDate.ConvertStringToDatetime());
            }

            if (request.ContingencyData.Radon?.IsSelect == true)
            {
                var ocId = contingenciesToAdd.First(c => c.TypeKey == ContingencyTypeKeyModel.Radon).Id;
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.FromDate, request.ContingencyData.Radon.FromDate, 5);
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.ToDate, request.ContingencyData.Radon.ToDate, 8, request.ContingencyData.Radon.FromDate.ConvertStringToDatetime());
            }

            if (request.ContingencyData.Inspection?.IsSelect == true)
            {
                var ocId = contingenciesToAdd.First(c => c.TypeKey == ContingencyTypeKeyModel.Inspection).Id;
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.FromDate, request.ContingencyData.Inspection.FromDate, 3);
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.ToDate, request.ContingencyData.Inspection.ToDate, 6, request.ContingencyData.Inspection.FromDate.ConvertStringToDatetime());
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.IsDefectAllowance, S(request.ContingencyData.Inspection.IsDefectAllowance), 0);
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.DefectAllowance, S(request.ContingencyData.Inspection.DefectAllowance), 0);
            }

            if (request.ContingencyData.Mortgage?.IsSelect == true)
            {
                var ocId = contingenciesToAdd.First(c => c.TypeKey == ContingencyTypeKeyModel.Mortgage).Id;
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.FromDate, request.ContingencyData.Mortgage.FromDate, 11, ShiftBusinessDays(request.PSSignDate.ConvertStringToDatetime().Value, 1));
                AddDetail(ocId, OfferContingencyParameterTypeKeyModel.ToDate, request.ContingencyData.Mortgage.ToDate, 12, ShiftBusinessDays(request.ContingencyData.Mortgage.FromDate.ConvertStringToDatetime().Value, 1));
            }

            if (detailsToAdd.Count > 0)
            {
                await context.OfferContingencyDetails.AddRangeAsync(detailsToAdd, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }

            if (contingenciesToAdd.Count > 0)
                await context.OfferContingencyLogs.AddRangeAsync(OfferContingency.AddLog(contingenciesToAdd), cancellationToken);

            if (detailsToAdd.Count > 0)
                await context.OfferContingencyDetailLogs.AddRangeAsync(OfferContingencyDetail.AddLog(detailsToAdd), cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return dto;
        }


        public async Task<DefaultResponse> UpdateEscalationClause(Domain.Entities.Offers.Offer offer, UpsertOfferCommandModel request, CancellationToken cancellationToken)
        {
            var now = DateTime.Now;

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
            var now = DateTime.Now;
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
            var now = DateTime.Now;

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
            var now = DateTime.Now;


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
            var now = DateTime.Now;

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
                var coBuyerExist = await context.CoBuyers.IgnoreQueryFilters().FirstOrDefaultAsync(a => a.OfferId == offer.Id, cancellationToken);
                if (coBuyerExist == null)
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
                        CreatedDate = DateTime.Now,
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
                    coBuyerExist.Address = request.CoBuyer.Address;
                    coBuyerExist.Email = request.CoBuyer.Email;
                    coBuyerExist.FirstName = request.CoBuyer.FirstName;
                    coBuyerExist.LastName = request.CoBuyer.LastName;
                    coBuyerExist.PhoneNumber = request.CoBuyer.PhoneNumber;
                    coBuyerExist.IsSameAddressWithBuyer = request.CoBuyer.IsSameAddressWithBuyer;
                    coBuyerExist.IsActive = true;
                    offer.CoBuyer = coBuyerExist;
                }
                await context.SaveChangesAsync(cancellationToken);

                await context.CoBuyerLogs.AddAsync(CoBuyer.AddLog(offer.CoBuyer), cancellationToken);
            }
            else
            {
                if (offer.CoBuyer != null)
                {
                    offer.CoBuyer.IsActive = false;
                }
            }
            await context.SaveChangesAsync(cancellationToken);
            return DefaultResponse.Successful();
        }

        public async Task DeleteDocuments(List<string> documentIds, long offerId, CancellationToken cancellationToken)
        {
            var keepIds = documentIds
                .Select(EncryptDecryptHelper.Decrypt)
                .Where(x => x.HasValue)
                .Select(x => x.Value)
                .ToHashSet();

            var list = await context.OfferDocuments
                .Where(a => a.OfferId == offerId && !keepIds.Contains(a.Id) && (a.TypeKey == DocumentTypeKeyModel.PreApproval || a.TypeKey == DocumentTypeKeyModel.CheckDocument ) )
                .ToListAsync(cancellationToken);

            var now = DateTime.Now;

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
            var now = DateTime.Now;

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

         
                using var scope = serviceProvider.CreateScope();
               var dbContext = scope.ServiceProvider.GetRequiredService<IOpenRealtorContext>();
            

            var attachments = await dbContext.OfferDocuments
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

                case EmailTypeModel.PdfBuyerNeedSign:
                    template = await mailService.GetEmailBody(
                                          EmailTypeModel.PdfBuyerNeedSign, cancellationToken,
                                          new Dictionary<string, string>
                                          {
                                              ["FullName"] = data.CoBuyer.Name,
                                              ["Address"] = data.Address,
                                              ["Link"] = mailService.GetOfferDetailLink(data.OfferId)
                                          });
                    subject = mailService.GetSubjectTitle(EmailTypeModel.PdfCoBuyerNeedSign, data.Address, data.Date);
                    await mailService.SendMail([data.Buyer.Email], subject, template, files);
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
            var datePart = DateTime.Now.ToString("yyyyMMdd");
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


        public string GetParam(OfferContingency oc, string key) =>
     oc?.OfferContingencyDetails?
       .Where(d => d.IsActive && d.ParameterTypeKey == key)
       .OrderByDescending(d => d.CreatedDate)
       .Select(d => d.ParameterValue)
       .FirstOrDefault();

        public DateTime? GetParamDate(OfferContingency oc, string key)
        {
            var s = GetParam(oc, key);
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (DateTime.TryParseExact(s, "o", CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out var dt))
                return dt;
            if (DateTime.TryParse(s, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out dt))
                return dt;
            return null;
        }

        public decimal? GetParamDecimal(OfferContingency oc, string key)
        {
            var s = GetParam(oc, key);
            if (string.IsNullOrWhiteSpace(s)) return null;
            return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var val)
                ? val : null;
        }

        public bool? GetParamBool(OfferContingency oc, string key)
        {
            var s = GetParam(oc, key);
            if (string.IsNullOrWhiteSpace(s)) return null;
            return bool.TryParse(s, out var b) ? b : null;
        }

        public DateTime ShiftBusinessDays(DateTime start, int deltaBusinessDays)
        {
            var date = start;
            var step = Math.Sign(deltaBusinessDays);
            var remaining = Math.Abs(deltaBusinessDays);

            while (remaining > 0)
            {
                date = date.AddDays(step);
                if (date.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday)
                    remaining--;
            }
            return date;
        }

        public DateOnly ShiftBusinessDays(DateOnly start, int deltaBusinessDays)
        {
            var date = start;
            var step = Math.Sign(deltaBusinessDays);
            var remaining = Math.Abs(deltaBusinessDays);

            while (remaining > 0)
            {
                date = date.AddDays(step);
                if (date.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday)
                    remaining--;
            }
            return date;
        }
    }
}
