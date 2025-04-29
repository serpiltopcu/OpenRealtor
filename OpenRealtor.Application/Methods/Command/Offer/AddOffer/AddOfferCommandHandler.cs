using MediatR;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Offer.AddOffer
{
    public class AddOfferCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddOfferCommand, DefaultResponse>
    {
        private long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(AddOfferCommand request, CancellationToken cancellationToken)
        {
            return await AddOfferHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddOfferHandle(AddOfferCommand request, CancellationToken cancellationToken)
        {
            if(_userId == 0)
            {
               _= await CreateUser(request, cancellationToken);
            }

            Domain.Entities.Offers.Offer dto = await AddOffer(request, cancellationToken);

            _ = AddContingency(request, dto);
            _ = AddDocuments(request, dto);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();

        }

        private async Task<DefaultResponse> CreateUser(AddOfferCommand request, CancellationToken cancellationToken)
        {
            var user= new User()
            {
                Name = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                CreatedDate = DateTime.UtcNow,
                DmlDate = DateTime.UtcNow,
                DmlType = DmlTypeModel.Insert,
                IsActive = true
            };

           await context.Users.AddAsync(user, cancellationToken);
           await context.SaveChangesAsync(cancellationToken);

            _userId = user.Id;
            return DefaultResponse.Successful();
        }

        private async Task<Domain.Entities.Offers.Offer> AddOffer(AddOfferCommand request, CancellationToken cancellationToken)
        {
            var dto = new Domain.Entities.Offers.Offer()
            {
                AdditionalDeposit = request.AdditionalDeposit,
                ClosingDate = request.ClosingDate,
                CreatedByUserId = _userId,
                CreatedDate = DateTime.UtcNow,
                DmlDate = DateTime.UtcNow,
                DmlType = DmlTypeModel.Insert,
                DownPayment = request.DownPayment,
                DownPaymentTypeKey = "%",
                IsActive = true,
                InitialDeposit = request.InitialDeposit,
                OfferValidityDate = request.OfferValidityDate,
                PropertyAddress = request.PropertyAddress,
                PropertyUsingType = request.PropertyUsingType,
                PSSignDate = request.PSSignDate,
                UserId = _userId,
                WillBuyWithSomeoneElse = request.WillBuyWithSomeoneElse
            };

            if (request.WillBuyWithSomeoneElse && request.CoBuyer != null)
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
                };
            }

            if (request.EscalationClause != null)
            {
                dto.EscalationClause = new Domain.Entities.Offers.EscalationClause()
                {
                    IncrementAmount = request.EscalationClause.IncrementAmount,
                    MaximumOfferPrice = request.EscalationClause.MaximumOfferPrice
                };
            }

            await context.Offers.AddAsync(dto, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            return dto;

        }

        private Domain.Entities.Offers.Offer AddContingency(AddOfferCommand request, Domain.Entities.Offers.Offer dto)
        {
            if (request.Contingency != null)
            {
                dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                {
                    Address = request.Contingency.OtherContingency.Address,
                    IsSelect = request.Contingency.OtherContingency.IsSelect,
                    TypeKey = ContingencyTypeKeyModel.Other
                });

                dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                {
                    IsSelect = request.Contingency.LeadPaint.IsSelect,
                    TypeKey = ContingencyTypeKeyModel.LeadPaint,
                });

                dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                {
                    IsSelect = request.Contingency.Pest.IsSelect,
                    FromDate = request.Contingency.Pest.FromDate,
                    ToDate = request.Contingency.Pest.ToDate,
                    TypeKey = ContingencyTypeKeyModel.PEST,
                });

                dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                {
                    IsSelect = request.Contingency.Radon.IsSelect,
                    FromDate = request.Contingency.Radon.FromDate,
                    ToDate = request.Contingency.Radon.ToDate,
                    TypeKey = ContingencyTypeKeyModel.Radon,
                });

                dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                {
                    IsSelect = request.Contingency.Inspection.IsSelect,
                    FromDate = request.Contingency.Inspection.FromDate,
                    ToDate = request.Contingency.Inspection.ToDate,
                    DefectAllowance = request.Contingency.Inspection.DefectAllowance,
                    IsDefectAllowance = request.Contingency.Inspection.IsDefectAllowance,
                    TypeKey = ContingencyTypeKeyModel.Inspection,
                });

                dto.Contingencies.Add(new Domain.Entities.Offers.OfferContingency()
                {
                    IsSelect = request.Contingency.Mortgage.IsSelect,
                    FromDate = request.Contingency.Mortgage.FromDate,
                    ToDate = request.Contingency.Mortgage.ToDate,
                    TypeKey = ContingencyTypeKeyModel.Mortgage,
                });
            }

            return dto;
        }

        private Domain.Entities.Offers.Offer AddDocuments(AddOfferCommand request, Domain.Entities.Offers.Offer dto)
        {

            if (request.PreApprovals != null && request.PreApprovals.Count > 0)
            {
                foreach (var item in request.PreApprovals)
                {
                    dto.Documents.Add(new Domain.Entities.Offers.OfferDocument()
                    {
                        DocumentTypeKey = DocumentTypeKeyModel.PreApproval,
                        FileName = item.FileName,
                        ContentType = item.ContentType,
                        File = item.File
                    });
                }
            }

            if (request.PictureOfChecks != null && request.PictureOfChecks.Count > 0)
            {
                foreach (var item in request.PictureOfChecks)
                {
                    dto.Documents.Add(new Domain.Entities.Offers.OfferDocument()
                    {
                        DocumentTypeKey = DocumentTypeKeyModel.PictureOfCheck,
                        FileName = item.FileName,
                        ContentType = item.ContentType,
                        File = item.File
                    });
                }
            }

            return dto;
        }

    }
}
