using Azure.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Dto.UsertModels;
using Shared.Helper;
using Shared.Interfaces;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.AddOffer
{
    public class AddOfferCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddOfferCommand, DefaultResponse>
    {
        private long _userId = currentUserService.GetUserId();
        private readonly DateTime _sysdate = DateTime.UtcNow;
        public async Task<DefaultResponse> Handle(AddOfferCommand request, CancellationToken cancellationToken)
        {
            return await AddOfferHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddOfferHandle(AddOfferCommand request, CancellationToken cancellationToken)
        {
            var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            if (_userId == 0)
            {
                _ = await CreateUser(request, cancellationToken);
            }
            
            Domain.Entities.Offers.Offer dto = await AddOffer(request, cancellationToken);

            _ = AddContingency(request, dto);
            _ = await AddDocuments(request, dto, cancellationToken);
            _ = await AddReferrerSource(dto.Id, request.ReferralSourceTypeKey, request.ReferralOtherText, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return DefaultResponse.Successful();

        }

        private async Task<DefaultResponse> CreateUser(AddOfferCommand request, CancellationToken cancellationToken)
        {
            var checkUser = await context.Users
                .Include(a => a.Documents)
                .AsNoTracking().FirstOrDefaultAsync(x => x.Email == request.Buyer.Email.Trim(), cancellationToken);

            if (checkUser == null)
            {
                checkUser = new User()
                {
                    Name = request.Buyer.FirstName,
                    LastName = request.Buyer.LastName,
                    Email = request.Buyer.Email.Trim(),
                    PhoneNumber = request.Buyer.PhoneNumber,
                    Address = request.Buyer.Address,
                    CreatedDate = _sysdate,
                    DmlType = DmlTypeModel.Insert,
                    Password = request.Buyer.Email,
                    IsActive = true
                };

                await context.Users.AddAsync(checkUser, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }

            _userId = checkUser.Id;
            return DefaultResponse.Successful();
        }

        private async Task<Domain.Entities.Offers.Offer> AddOffer(AddOfferCommand request, CancellationToken cancellationToken)
        {
            var dto = new Domain.Entities.Offers.Offer()
            {
                AdditionalDeposit = request.AdditionalDeposit,
                ClosingDate = request.ClosingDate.ConvertStringToDatetime().Value,
                CreatedByUserId = _userId,
                CreatedDate = _sysdate,
                DmlDate = _sysdate,
                DmlType = DmlTypeModel.Insert,
                DownPayment = request.DownPayment,
                DownPaymentTypeKey = DownPaymentTypeKeyModel.Percent,
                IsActive = true,
                InitialDeposit = request.InitialDeposit,
                OfferValidityDate = request.OfferValidityDate.ConvertStringToDatetime().Value,
                PropertyAddress = request.PropertyAddress,
                PropertyUsingTypeKey = request.PropertyUsingTypeKey,
                PSSignDate = request.PSSignDate.ConvertStringToDatetime().Value,
                ClosingTime = request.ClosingTime,
                OfferValidityTime = request.OfferValidityTime,
                PayOptionTypeKey = request.PayOptionTypeKey,
                PurchasePrice = request.PurchasePrice,
                StatusKey = OfferStatusKeyModel.New
            };
            await context.Offers.AddAsync(dto, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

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

            if (request.EscalationClause != null && request.EscalationClause.IsSelect)
            {
                dto.EscalationClause = new Domain.Entities.Offers.EscalationClause()
                {
                    IncrementAmount = request.EscalationClause.IncrementAmount.Value,
                    MaximumOfferPrice = request.EscalationClause.MaximumOfferPrice.Value,
                    CreatedByUserId = _userId,
                    CreatedDate = _sysdate,
                    OfferId = dto.Id
                };
            }
            return dto;
        }

        private async Task<DefaultResponse> AddReferrerSource(long offerId, string referrerSource, string otherText, CancellationToken cancellationToken)
        {
            await context.ReferralSources.AddAsync(new Domain.Entities.General.ReferralSource()
            {
                OfferId = offerId,
                IsActive = true,
                SourceKey = referrerSource,
                OtherText = otherText,
                CreatedDate = _sysdate,
                CreatedByUserId = _userId
            }, cancellationToken);
            return DefaultResponse.Successful();
        }

        private Domain.Entities.Offers.Offer AddContingency(AddOfferCommand request, Domain.Entities.Offers.Offer dto)
        {
            if (request.ContingencyData != null)
            {
                if (request.ContingencyData.CustomContingency.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                    {
                        Address = request.ContingencyData.CustomContingency.Address,
                        IsSelect = request.ContingencyData.CustomContingency.IsSelect,
                        TypeKey = ContingencyTypeKeyModel.Other,
                        CreatedByUserId = _userId,
                        CreatedDate = _sysdate,
                        OfferId = dto.Id
                    });

                if (request.ContingencyData.LeadPaint.IsSelect)
                    dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                    {
                        IsSelect = request.ContingencyData.LeadPaint.IsSelect,
                        TypeKey = ContingencyTypeKeyModel.LeadPaint,
                        CreatedByUserId = _userId,
                        CreatedDate = _sysdate,
                        OfferId = dto.Id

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
                        OfferId = dto.Id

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
                        OfferId = dto.Id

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
                        OfferId = dto.Id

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
                        OfferId = dto.Id
                    });
            }

            return dto;
        }

        private async Task<long> AddDocument(AddOfferDocumentModel item, string type, CancellationToken cancellationToken)
        {
            var model = new Domain.Entities.Users.UserDocument()
            {
                DocumentTypeKey = type,
                FileName = item.FileName,
                ContentType = item.ContentType,
                File = item.File,
                CreatedByUserId = _userId,
                CreatedDate = _sysdate,
                IsActive = true,
                UserId = _userId
            };

            await context.UserDocuments.AddAsync(model, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return model.Id;
        }

        private async Task<Domain.Entities.Offers.Offer> AddDocuments(AddOfferCommand request, Domain.Entities.Offers.Offer dto, CancellationToken cancellationToken)
        {

            if (request.PreApprovalDocuments != null && request.PreApprovalDocuments.Count > 0)
            {
                foreach (var item in request.PreApprovalDocuments.Where(a => a.Id == null))
                {
                    item.Id = await AddDocument(item, UserDocumentTypeKeyModel.PreApproval, cancellationToken);
                }
            }


            if (request.InitialDepositDocuments != null && request.InitialDepositDocuments.Count > 0)
            {
                foreach (var item in request.InitialDepositDocuments.Where(a => a.Id == null))
                {
                    item.Id = await AddDocument(item, UserDocumentTypeKeyModel.InitialDeposit, cancellationToken);
                }
            }

            await context.OfferDocuments.AddRangeAsync(request.PreApprovalDocuments.Select(a => new Domain.Entities.Offers.OfferDocument()
            {
                OfferId = dto.Id,
                DocumentId = a.Id.Value,
                TypeKey = DocumentTypeKeyModel.PreApproval,
                CreatedByUserId = _userId,
                CreatedDate = _sysdate,
                IsActive = true,
            }), cancellationToken);


            await context.OfferDocuments.AddRangeAsync(request.InitialDepositDocuments.Select(a => new Domain.Entities.Offers.OfferDocument()
            {
                OfferId = dto.Id,
                DocumentId = a.Id.Value,
                TypeKey = DocumentTypeKeyModel.PictureOfCheck,
                CreatedByUserId = _userId,
                CreatedDate = _sysdate,
                IsActive = true,
            }), cancellationToken);

            return dto;
        }

    }
}
