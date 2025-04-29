using Humanizer;
using MediatR;
using OpenRealtor.Application.Methods.Command.Offer.UpdateOffer;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            _ = UpdateCoBuyer(offer, request);
            _ = UpdateDocument(offer, request);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }

        private DefaultResponse UpdateOffer(Domain.Entities.Offers.Offer offer, UpdateOfferCommand request)
        {
            offer.PropertyAddress = request.PropertyAddress;
            offer.PropertyUsingType = request.PropertyUsingType;
            offer.PurchasePrice = request.PurchasePrice;
            offer.OfferValidityDate = request.OfferValidityDate;
            offer.UseLoan = request.UseLoan;
            offer.DownPayment = request.DownPayment;
            offer.InitialDeposit = request.InitialDeposit;
            offer.AdditionalDeposit = request.AdditionalDeposit;
            offer.PSSignDate = request.PSSignDate;
            offer.ClosingDate = request.ClosingDate;
            offer.DmlUserId = _userId;
            offer.DmlDate = DateTime.UtcNow;
            offer.DmlType = DmlTypeModel.Update;

            return DefaultResponse.Successful();

        }

        private DefaultResponse UpdateContingency(Domain.Entities.Offers.Offer offer, UpdateOfferCommand request)
        {
            if (request.Contingency != null)
            {
                foreach (var item in offer.Contingencies)
                {
                    if (item.TypeKey == ContingencyTypeKeyModel.Other)
                    {
                        item.Address = request.Contingency.OtherContingency.Address;
                        item.IsSelect = request.Contingency.OtherContingency.IsSelect;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.LeadPaint)
                    {
                        item.IsSelect = request.Contingency.LeadPaint.IsSelect;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.PEST)
                    {
                        item.FromDate = request.Contingency.Pest.FromDate;
                        item.ToDate = request.Contingency.Pest.ToDate;
                        item.IsSelect = request.Contingency.Pest.IsSelect;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.Radon)
                    {
                        item.FromDate = request.Contingency.Radon.FromDate;
                        item.ToDate = request.Contingency.Radon.ToDate;
                        item.IsSelect = request.Contingency.Pest.IsSelect;
                    }
                    if (item.TypeKey == ContingencyTypeKeyModel.Inspection)
                    {
                        item.FromDate = request.Contingency.Inspection.FromDate;
                        item.ToDate = request.Contingency.Inspection.ToDate;
                        item.IsSelect = request.Contingency.Inspection.IsSelect;
                        item.DefectAllowance = request.Contingency.Inspection.DefectAllowance;
                        item.IsDefectAllowance = request.Contingency.Inspection.IsDefectAllowance;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.Mortgage)
                    {
                        item.FromDate = request.Contingency.Mortgage.FromDate;
                        item.ToDate = request.Contingency.Mortgage.ToDate;
                        item.IsSelect = request.Contingency.Mortgage.IsSelect;
                    }

                    if (item.TypeKey == ContingencyTypeKeyModel.PEST)
                    {
                        item.FromDate = request.Contingency.Pest.FromDate;
                        item.ToDate = request.Contingency.Pest.ToDate;
                        item.IsSelect = request.Contingency.Pest.IsSelect;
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

        private DefaultResponse UpdateCoBuyer(Domain.Entities.Offers.Offer offer, UpdateOfferCommand request)
        {
            if (request.WillBuyWithSomeoneElse)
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
