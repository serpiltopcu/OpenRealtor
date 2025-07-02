using MediatR;
using OpenRealtor.Application.Methods.Command.Offer.AddPreparation;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.AddPreparation;

internal class AddPreparationCommandhandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddPreparationCommand, DefaultResponse>
{

    public async Task<DefaultResponse> Handle(AddPreparationCommand request, CancellationToken cancellationToken)
    {
        return await AddPreparationHandle(request, cancellationToken);
    }

    private async Task<DefaultResponse> AddPreparationHandle(AddPreparationCommand request, CancellationToken cancellationToken)
    {
        long _userId = currentUserService.GetUserId();
        await context.OfferPreparationStatuses.AddAsync(new Domain.Entities.Offers.OfferPreparationStatus()
        {
            UserId = _userId,
            HasPreApproval = true,
            HasInitialDeposit = true,
            IsActive = true,
            DmlDate = DateTime.UtcNow,
            DmlUserId = _userId,
            DmlType = DmlTypeModel.Insert
        }, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        return DefaultResponse.Successful();
    }
}