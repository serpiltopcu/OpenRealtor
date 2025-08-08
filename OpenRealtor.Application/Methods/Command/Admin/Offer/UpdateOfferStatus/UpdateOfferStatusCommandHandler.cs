using MediatR;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Admin.Offer.UpdateOfferStatus
{
    public class UpdateOfferStatusCommandHAndler(IOpenRealtorContext context, ICurrentUserService currentUserService, IAdminService adminService) : IRequestHandler<UpdateOfferStatusCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(UpdateOfferStatusCommand request, CancellationToken cancellationToken)
        {
            return await UpdateOfferStatus(request, cancellationToken);
        }

        private async Task<DefaultResponse> UpdateOfferStatus(UpdateOfferStatusCommand request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse.Failure("YouAreNotAdmin");

            var offer = await context.Offers.FindAsync([request.Id], cancellationToken: cancellationToken);

            if (offer == null) return DefaultResponse.Failure("OfferIsNotFound");

            offer.StatusKey = request.StatusKey;
            offer.StatusReason = request.Reason;
            offer.DmlDate = DateTime.UtcNow;
            offer.DmlType = DmlTypeModel.Update;
            offer.DmlUserId = currentUserService.GetUserId();

            await context.OfferLogs.AddAsync(Domain.Entities.Offers.Offer.AddLog(offer), cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
