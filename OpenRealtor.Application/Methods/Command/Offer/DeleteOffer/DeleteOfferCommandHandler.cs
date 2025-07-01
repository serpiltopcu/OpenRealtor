using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Offer.DeleteOffer
{
    public class DeleteOfferCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<DeleteOfferCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(DeleteOfferCommand request, CancellationToken cancellationToken)
        {
            return await DeleteOffer(request, cancellationToken);
        }

        private async Task<DefaultResponse> DeleteOffer(DeleteOfferCommand request, CancellationToken cancellationToken)
        {
            var id = EncryptDecryptHelper.Decrypt(request.Id);
            if (id == null)
                return DefaultResponse.Failure("OfferIsNotFound");

            var offer = await context.Offers.FindAsync([id], cancellationToken: cancellationToken);

            if(offer == null) return DefaultResponse.Failure("OfferIsNotFound");

            offer.IsActive = false;
            offer.DmlDate = DateTime.UtcNow;
            offer.DmlType = DmlTypeModel.Delete;
            offer.DmlUserId = currentUserService.GetUserId();

            await context.OfferLogs.AddAsync(Domain.Entities.Offers.Offer.AddOfferLog(offer), cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
            return DefaultResponse.Successful();
        }
    }
}
