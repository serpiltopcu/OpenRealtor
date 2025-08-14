using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Query.HomePreference.GetDetail
{
    public class GetDetailQueryHandler(IOpenRealtorContext context, IDefinitionService definitionService) : IRequestHandler<GetDetailQuery, DefaultResponse<GetDetailDto>>
    {
        public async Task<DefaultResponse<GetDetailDto>> Handle(GetDetailQuery request, CancellationToken cancellationToken)
        {
            return await GetList(request, cancellationToken);
        }

        private async Task<DefaultResponse<GetDetailDto>> GetList(GetDetailQuery request, CancellationToken cancellationToken)
        {
            var id = EncryptDecryptHelper.Decrypt(request.Id);

            var data = await context.HomeSearchPreferences.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id , cancellationToken);

            if (data == null)
                return DefaultResponse<GetDetailDto>.Failure("HomePreerenceIsNotFound!");

            var model = new GetDetailDto()
            {
                Id = request.Id,
                BathroomCount = data.BathroomCountKey,
                BedroomCount = data.BedroomCountKey,
                BuyingTimeframe =  data.BuyingTimeframeKey,
                HomeTypes = data.HomeTypeKeys.Split(","),
                MaxPrice = data.MaxPrice,
                MinPrice = data.MinPrice,
                OptionMustToHaves = data.NewMustOptions.IsNullOrEmpty() ? data.NewMustOptions.Split(",") : [],
                OptionNiceToHaves = data.NewNiceOptions.IsNullOrEmpty() ? data.NewNiceOptions.Split(",") : [],
                NiceToHaves = data.NewNiceOptions.Split(","),
                MustToHaves = data.MustToHaveKeys.Split(","),
                WantToLiveIns = data.WantToLiveInKeys.Split(","),
                StatusKey = data.StatusKey
            };

            return DefaultResponse<GetDetailDto>.Successful(model);
        }
    }
}
