using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Dto;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.UpdateOffer
{
    public class UpdateOfferCommandHandler(
        IOpenRealtorContext context,
        ICurrentUserService currentUserService,
        IOfferService offerService
    ) : IRequestHandler<UpsertOfferCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();

        public async Task<DefaultResponse> Handle(UpsertOfferCommand request, CancellationToken ct)
        {
            return await UpdateOfferHandle(request, ct);
        }

        private async Task<DefaultResponse> UpdateOfferHandle(UpsertOfferCommand request, CancellationToken ct)
        {
            var offerId = EncryptDecryptHelper.Decrypt(request.Id);
            if (offerId is null)
                return DefaultResponse.Failure("InvalidOfferId");

            await using var tx = await context.Database.BeginTransactionAsync(ct);

            var offer = await context.Offers
                .Include(a => a.Buyer)
                .Include(a => a.CoBuyer)
                .Include(a => a.Contingencies)
                .Include(a => a.EscalationClause)
                .Include(a => a.Documents)
                .FirstOrDefaultAsync(a => a.Id == offerId.Value, ct);

            if (offer == null)
                return DefaultResponse.Failure("OfferIsNotFound");

            await offerService.UpdateOffer(offer, request, ct);

            if (request.ContingencyData != null)
                await offerService.UpdateContingency(offer, request, ct);

            if (request.EscalationClause != null)
                await offerService.UpdateEscalationClause(offer, request, ct);

            if (request.Buyer != null)
            {
                await offerService.UpdateBuyer(offer, request, ct);

                if(offer.CreatedByUserId  == currentUserService.GetUserId())
                    await offerService.UpdateUserInfo(request.Buyer, ct);
            }

            if (request.CoBuyer != null)
                await offerService.UpdateCoBuyer(offer, request, ct);

            await offerService.UpdateDocument(offer, request, ct);

            await context.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

           
            return DefaultResponse.Successful();
        }

    }
}
