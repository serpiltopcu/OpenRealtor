using Humanizer;
using MediatR;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.OfferModel;
using Shared.Interfaces;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.UpdateOffer
{
    public class UpdateOfferCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IOfferService offerService) : IRequestHandler<UpsertOfferCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(UpsertOfferCommand request, CancellationToken cancellationToken)
        {
            return await UpdateOfferHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse> UpdateOfferHandle(UpsertOfferCommand request, CancellationToken cancellationToken)
        {
            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            var offer = await context.Offers.FindAsync([request.OfferId], cancellationToken);

            if (offer == null)
            {
                return DefaultResponse.Failure("Offer not found");
            }

            _ =await offerService.UpdateOffer(offer, request, cancellationToken);
            _ =await offerService.UpdateContingency(offer, request,cancellationToken);
            _ =await offerService.UpdateEscalationClause(offer, request, cancellationToken);
            _ =await offerService.UpdateBuyer(offer, request, cancellationToken);
            _ =await offerService.UpdateCoBuyer(offer, request, cancellationToken);
            _ =await UpdateDocument(offer, request, cancellationToken);

            _ = await offerService.AddDocuments([.. request.InitialDepositDocuments.Where(a=>a.Id==null)], DocumentTypeKeyModel.InitialDepositDocument, request.OfferId, cancellationToken);
            _ = await offerService.AddDocuments([.. request.PreApprovalDocuments.Where(a => a.Id == null)], DocumentTypeKeyModel.PreApproval, request.OfferId, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return DefaultResponse.Successful();
        }

        private async Task<DefaultResponse> UpdateDocument(Domain.Entities.Offers.Offer offer, UpsertOfferCommand request, CancellationToken cancellationToken)
        {
            var initialDepositDocumentIds = request.InitialDepositDocuments.Where(a => a.Id != null).Select(a => a.Id.Value).ToList() ?? [];
            var preApprovalDocumentIds = request.PreApprovalDocuments.Where(a => a.Id != null).Select(a => a.Id.Value).ToList() ?? [];

            var allDocumentIds = initialDepositDocumentIds
                .Concat(preApprovalDocumentIds)
                .ToList();

           await offerService.DeleteDocuments(allDocumentIds, offer.Id, cancellationToken);

            return DefaultResponse.Successful();
        }

    }
}
