using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql.Replication;
using OpenRealtor.Application.Methods.Query.HomePreference.GetDetail;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.DefinitionModels;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.HomePreference.GetDetail
{
    public class GetDetailQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IDefinitionService definitionService) : IRequestHandler<GetDetailQuery, DefaultResponse<GetDetailDto>>
    {
        private List<GetDefinitionKeyModel> _definitionKeys;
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
                Id = EncryptDecryptHelper.Encrypt(a.Id),
                BathroomCount = data.BathroomCountKey,
                BedroomCount = data.BedroomCountKey,
                BuyingTimeframe = definitionService.GetDefinitionValue(_definitionKeys, DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, a.BuyingTimeframeKey),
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
