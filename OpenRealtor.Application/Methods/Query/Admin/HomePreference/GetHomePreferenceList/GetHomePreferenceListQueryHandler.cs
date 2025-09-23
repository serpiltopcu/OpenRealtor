using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.DefinitionModels;
using Shared.Helper;
using Shared.Interfaces;
using System.Linq.Dynamic.Core;

namespace OpenRealtor.Application.Methods.Query.Admin.HomePreference.GetHomePreferenceList
{
    internal class GetHomePreferenceListQueryHandler(IOpenRealtorContext context, IAdminService adminService, IDefinitionService definitionService) : IRequestHandler<GetHomePreferenceListQuery, DefaultResponse<List<GetHomePreferenceListDto>>>
    {
        private List<GetDefinitionKeyModel> _definitionKeys;
        public async Task<DefaultResponse<List<GetHomePreferenceListDto>>> Handle(GetHomePreferenceListQuery request, CancellationToken cancellationToken)
        {
            return await GetHomePreferenceList(request, cancellationToken);
        }

        public async Task<DefaultResponse<List<GetHomePreferenceListDto>>> GetHomePreferenceList(GetHomePreferenceListQuery request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse<List<GetHomePreferenceListDto>>.Failure("Admin:YouAreNotAdmin");

            var query = context.HomeSearchPreferences
                .Where(a => a.IsActive);

            _definitionKeys = await definitionService.GetDefinitionDetails([DefinitionKeyModel.HomePreferenceStatusKey, DefinitionKeyModel.HomePreferenceHomeTypeKey, DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, DefinitionKeyModel.HomePreferenceOptionKey], cancellationToken);

            if (!request.Keyword.IsNullOrEmpty())
            {

                var homeTypeHitKeys = _definitionKeys
                  .Where(d => d.DefinitionId == DefinitionKeyModel.HomePreferenceHomeTypeKey
                               && !string.IsNullOrEmpty(d.Value)
                              && d.Value.Contains(request.Keyword, StringComparison.OrdinalIgnoreCase))
                  .Select(d => d.Value)
                  .ToList();

                var optionHitKeys = _definitionKeys
                    .Where(d => d.DefinitionId == DefinitionKeyModel.HomePreferenceOptionKey
                              && !string.IsNullOrEmpty(d.Value)
                                && d.Value.Contains(request.Keyword, StringComparison.OrdinalIgnoreCase))
                    .Select(d => d.Value)
                    .ToList();


                query = query.Where(a => a.WantToLiveInKeys.Contains(request.Keyword) ||
                 a.Email.Contains(request.Keyword) ||
                 a.Phone.Contains(request.Keyword) ||
                a.Name.Contains(request.Keyword) || (homeTypeHitKeys.Count > 0 &&
                        homeTypeHitKeys.Any(k => EF.Functions.Like("," + (a.HomeTypeKeys ?? "") + ",", "%," + k + ",%")))

                          || (optionHitKeys.Count > 0 &&
                              optionHitKeys.Any(k => EF.Functions.Like("," + (a.MustToHaveKeys ?? "") + ",", "%," + k + ",%")))
                          || (optionHitKeys.Count > 0 &&
                              optionHitKeys.Any(k => EF.Functions.Like("," + (a.NiceToHaveKeys ?? "") + ",", "%," + k + ",%")))
                          || (!string.IsNullOrEmpty(a.NewMustOptions) && a.NewMustOptions.Contains(request.Keyword))
                          || (!string.IsNullOrEmpty(a.NewNiceOptions) && a.NewNiceOptions.Contains(request.Keyword))
            );

            }

            if (!request.StatusKey.IsNullOrEmpty())
                query = query.Where(a => a.StatusKey == request.StatusKey);

            var data = await query
                .AsNoTracking()
                .OrderBy($"{request.Type} {request.Sort}")
                .Skip(request.Skip)
                .Take(request.Take)
                .ToListAsync(cancellationToken);

            var model = data.Select(a => new GetHomePreferenceListDto()
            {
                Id = a.Id,
                BathroomCount = a.BathroomCountKey,
                BedroomCount = a.BedroomCountKey,
                BuyingTimeframe = definitionService.GetDefinitionValue(_definitionKeys, DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, a.BuyingTimeframeKey),
                HomeTypes = GetHomeTypes(a.HomeTypeKeys),
                MaxPrice = a.MaxPrice,
                MinPrice = a.MinPrice,
                MustToHaves = AddOptinal(a.NewMustOptions, a.MustToHaveKeys),
                NiceToHaves = AddOptinal(a.NewNiceOptions, a.NiceToHaveKeys),
                WantToLiveIns = a.WantToLiveInKeys.Replace(",",", "),
                StatusKey = a.StatusKey,
                Status = definitionService.GetDefinitionValue(_definitionKeys, DefinitionKeyModel.HomePreferenceStatusKey, a.StatusKey),
                CreatedDate = a.CreatedDate.ConvertToSpecialFormat(),
                User = new GetHomePreferenceUserInfoDto()
                {
                    UserId = a.CreatedByUserId,
                    Email = a.Email,
                    Name = a.Name,
                    Phone = a.Phone
                }
            }).ToList();

            return DefaultResponse<List<GetHomePreferenceListDto>>.Successful(model);
        }
        string WithCommas(string s) => s == null ? "," : (s.StartsWith(",") ? s : "," + s) + (s.EndsWith(",") ? "" : ",");
        private string GetHomeTypes(string typeKeys)
        {
            var homeTypes = new List<string>();
            foreach (var item in typeKeys.Split(","))
            {
                var value = definitionService.GetDefinitionValue(_definitionKeys, DefinitionKeyModel.HomePreferenceHomeTypeKey, item);
                homeTypes.Add(value);
            }
            return string.Join(", ", homeTypes);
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
                var value = definitionService.GetDefinitionValue(_definitionKeys, DefinitionKeyModel.HomePreferenceOptionKey, item);
                list.Add(value);
            }

            return string.Join(", ", list);
        }
    }
}