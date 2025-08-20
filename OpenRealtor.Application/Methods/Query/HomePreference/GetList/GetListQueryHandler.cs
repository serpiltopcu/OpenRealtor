using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql.Replication;
using OpenRealtor.Application.Methods.Query.HomePreference.GetList;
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

namespace OpenRealtor.Application.Methods.Query.HomePreference.GetList
{
    public class GetListQueryHandler(IOpenRealtorContext context, ICurrentUserService currentUserService, IDefinitionService definitionService) : IRequestHandler<GetListQuery, DefaultResponse<List<GetListDto>>>
    {
        private List<GetDefinitionKeyModel> _definitionKeys;
        public async Task<DefaultResponse<List<GetListDto>>> Handle(GetListQuery request, CancellationToken cancellationToken)
        {
            return await GetList(request, cancellationToken);
        }

        private async Task<DefaultResponse<List<GetListDto>>> GetList(GetListQuery request, CancellationToken cancellationToken)
        {
            var list = await context.HomeSearchPreferences.AsNoTracking().Where(a => a.CreatedByUserId == currentUserService.GetUserId())
                .OrderByDescending(a=>a.CreatedDate)
                .ToListAsync(cancellationToken);

            _definitionKeys = await definitionService.GetDefinitionDetails([DefinitionKeyModel.HomePreferenceStatusKey, DefinitionKeyModel.HomePreferenceHomeTypeKey, DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, DefinitionKeyModel.HomePreferenceOptionKey], cancellationToken);

            var model = list.Select(a => new GetListDto()
            {
                Id = EncryptDecryptHelper.Encrypt(a.Id),
                BathroomCount = a.BathroomCountKey,
                BedroomCount = a.BedroomCountKey,
                BuyingTimeframe = definitionService.GetDefinitionValue(_definitionKeys, DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, a.BuyingTimeframeKey),
                HomeTypes =GetHomeTypes(a.HomeTypeKeys),
                MaxPrice = a.MaxPrice,
                MinPrice = a.MinPrice,
                MustToHaves = AddOptinal(a.NewMustOptions, a.MustToHaveKeys),
                NiceToHaves = AddOptinal(a.NewNiceOptions, a.NiceToHaveKeys),
                WantToLiveIns = a.WantToLiveInKeys.Replace(",", ", "),
                StatusKey = a.StatusKey,
                Status = definitionService.GetDefinitionValue(_definitionKeys, DefinitionKeyModel.HomePreferenceStatusKey, a.StatusKey ),
                CreatedDate = a.CreatedDate.ConvertToSpecialFormat(),
            }).ToList();

            return DefaultResponse<List<GetListDto>>.Successful(model);
        }

        private string GetHomeTypes(string typeKeys)
        {
            var homeTypes = new List<string>();
            foreach (var item in typeKeys.Split(","))
            {
                var value = definitionService.GetDefinitionValue(_definitionKeys, DefinitionKeyModel.HomePreferenceHomeTypeKey, item);
                homeTypes.Add(value);
            }
            return string.Join(",", homeTypes);
        }


        private string AddOptinal(string optinal, string haveData)
        {

            if (optinal != null && optinal.Length > 0)
            {
                haveData = $"{haveData}, {optinal}";
            }

            var list = new List<string>();
            foreach (var item in haveData.Split(","))
            {
                var value = definitionService.GetDefinitionValue(_definitionKeys,DefinitionKeyModel.HomePreferenceOptionKey, item);
                list.Add(value);
            }

            return string.Join(",", list);
        }

    }
}
