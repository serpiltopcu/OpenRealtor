using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Form.AddHomePreference
{

    public class AddHomePreferenceCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddHomePreferenceCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(AddHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            return await AddHomePreference(request, cancellationToken);
        }

        private async Task<DefaultResponse> AddHomePreference(AddHomePreferenceCommand request, CancellationToken cancellationToken)
        {
            var dto = new Domain.Entities.Form.HomeSearchPreference()
            {
                BedroomCount = request.BedroomCount,
                BuyingTimelineKey = request.BuyingTimelineKey,
                HomeTypeCombo = request.HomeTypeCombo,
                HomeTypeMulti = request.HomeTypeMulti,
                HomeTypeSingle = request.HomeTypeSingle,
                MustHaves = request.MustHaves,
                Name = request.Name,
                Email = request.Email,
                NiceToHaves = request.NiceToHaves,
                PreferredCities = request.WantToLiveIn,
                PriceMax = request.PriceMax,
                PriceMin = request.PriceMin,
                ReferralSourceKey = request.ReferralSourceKey,
                IsActive = true,
                CreatedByUserId = currentUserService.GetUserId(),
                CreatedDate = DateTime.UtcNow
            };
            await context.HomeSearchPreferences.AddAsync(dto, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}

