using Humanizer;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Helper;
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

            long? offerId = EncryptDecryptHelper.Decrypt(request.Id);
            var offer = await context.Offers
                      .Include(a => a.Buyer)
                .Include(a => a.CoBuyer)
                .Include(a => a.Contingencies)
                .Include(a => a.EscalationClause)
                .Include(a => a.Documents)
                .FirstOrDefaultAsync(a => a.Id == offerId, cancellationToken);

            if (offer == null)
            {
                return DefaultResponse.Failure("Offer not found");
            }

            _ = await offerService.UpdateOffer(offer, request, cancellationToken);
            _ = await offerService.UpdateContingency(offer, request, cancellationToken);
            _ = await offerService.UpdateEscalationClause(offer, request, cancellationToken);
            _ = await offerService.UpdateBuyer(offer, request, cancellationToken);
            _ = await offerService.UpdateCoBuyer(offer, request, cancellationToken);
            _ = await UpdateDocument(offer, request, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            await offerService.AddPdfMail(request.Buyer.FirstName, request.Buyer.LastName, request.Buyer.Email, request.PdfAttachment, EmailTypeModel.PdfSender, cancellationToken);
            await offerService.AddPdfMail(request.Buyer.FirstName, request.Buyer.LastName, null, request.PdfAttachment, EmailTypeModel.PdfReceive, cancellationToken);

            return DefaultResponse.Successful();
        }

        private async Task<DefaultResponse> UpdateDocument(Domain.Entities.Offers.Offer offer, UpsertOfferCommand request, CancellationToken cancellationToken)
        {
            var checkTableIds = request.CheckDocuments.Where(a => !a.Id.IsNullOrEmpty()).Select(a => a.Id).ToList() ?? [];
            var preApprovalTableIds = request.PreApprovalDocuments.Where(a => !a.Id.IsNullOrEmpty()).Select(a => a.Id).ToList() ?? [];

            var allTableIds = checkTableIds
                .Concat(preApprovalTableIds)
                .ToList() ?? [];

            await offerService.DeleteDocuments(allTableIds, offer.Id, cancellationToken);

            await offerService.AddDocuments(request.PreApprovalDocuments.Where(a => a.Id.IsNullOrEmpty()).Select(a => a.DocumentId).ToList(), DocumentTypeKeyModel.PreApproval, offer.Id, cancellationToken);
            await offerService.AddDocuments(request.CheckDocuments.Where(a => a.Id.IsNullOrEmpty()).Select(a => a.DocumentId).ToList(), DocumentTypeKeyModel.CheckDocument, offer.Id, cancellationToken);

            return DefaultResponse.Successful();
        }

    }
}
