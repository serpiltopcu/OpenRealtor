using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Offer.UpdateOffer
{
    public class UpdateOfferCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<UpdateOfferCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(UpdateOfferCommand request, CancellationToken cancellationToken)
        {
            return await UpdateOfferHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse> UpdateOfferHandle(UpdateOfferCommand request, CancellationToken cancellationToken)
        {
            var offer = await context.Offers.FindAsync(request.OfferId);

            if (offer == null)
            {
                return DefaultResponse.Failure("Offer not found");
            }

            _ = UpdateOffer(offer, request);
            _ = UpdateContingency(offer, request);
            _ = UpdateEscalationClause(offer, request);
            _ = UpdateBuyer(offer, request);
            _ = UpdateCoBuyer(offer, request);
            _ = UpdateDocument(offer, request);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }

        private DefaultResponse UpdateOffer(Domain.Entities.Offers.Offer offer, UpdateOfferCommand request)
        {
            offer.PropertyAddress = request.PropertyAddress;
            offer.PropertyUsingTypeKey = request.PropertyUsingTypeKey;
            offer.PurchasePrice = request.PurchasePrice;
            offer.OfferValidityDate = request.OfferValidityDate.ConvertStringToDatetime().Value;
            offer.PayOptionTypeKey = request.PayOptionTypeKey;
            offer.DownPayment = request.DownPayment;
            offer.InitialDeposit = request.InitialDeposit;
            offer.AdditionalDeposit = request.AdditionalDeposit;
            offer.PSSignDate = request.PSSignDate.ConvertStringToDatetime().Value;
            offer.ClosingDate = request.ClosingDate.ConvertStringToDatetime().Value;
            offer.DmlUserId = _userId;
            offer.DmlDate = DateTime.UtcNow;
            offer.DmlType = DmlTypeModel.Update;

            return DefaultResponse.Successful();

        }

        private DefaultResponse UpdateContingency(Domain.Entities.Offers.Offer offer, UpdateOfferCommand request)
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
            return DefaultResponse.Successful();
        }

        private DefaultResponse UpdateEscalationClause(Domain.Entities.Offers.Offer offer, UpdateOfferCommand request)
        {
            if (request.EscalationClause == null)
            {
                if (offer.EscalationClause != null)
                    offer.EscalationClause.IsActive = false;

            }
            else
            {
                if (offer.EscalationClause == null)
                {
                    offer.EscalationClause = new Domain.Entities.Offers.EscalationClause()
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
                }
            }

            return DefaultResponse.Successful();
        }

        private DefaultResponse UpdateBuyer(Domain.Entities.Offers.Offer offer, UpdateOfferCommand request)
        {
           
            offer.Buyer.FirstName = request.Buyer.FirstName;
            offer.Buyer.LastName = request.Buyer.LastName;
            offer.Buyer.Address = request.Buyer.Address;
            offer.Buyer.Email = request.Buyer.Email;
            offer.Buyer.PhoneNumber = request.Buyer.PhoneNumber;
            offer.Buyer.DmlType = DmlTypeModel.Update;
            offer.Buyer.DmlDate = DateTime.UtcNow;
            offer.Buyer.DmlUserId = _userId;

            return DefaultResponse.Successful();
        }

        private DefaultResponse UpdateCoBuyer(Domain.Entities.Offers.Offer offer, UpdateOfferCommand request)
        {
            if (request.Buyer.WillBuyWithSomeoneElse)
            {
                offer.CoBuyer = new Domain.Entities.Offers.CoBuyer()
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
            else
            {
                if (offer.CoBuyer != null)
                {
                    offer.CoBuyer.IsActive = false;
                }
            }

            return DefaultResponse.Successful();
        }


        private DefaultResponse UpdateDocument(Domain.Entities.Offers.Offer offer, UpdateOfferCommand request)
        {

            return DefaultResponse.Successful();
        }

    }
}
