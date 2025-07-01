using Microsoft.CodeAnalysis.CSharp.Syntax;
using OpenRealtor.Domain.Entities.Base;
using OpenRealtor.Domain.Entities.Logs.HomeSearchPreferenceLogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.Entities.HomeSearchPreferences;

public class HomeSearchPreference : BaseEntity
{
    public decimal MinPrice { get; set; }
    public decimal MaxPrice { get; set; }
    public string HomeTypeKeys { get; set; }
    public string BuyingTimeframeKey { get; set; }
    public string WantToLiveInKeys { get; set; }
    public string BedroomCountKey { get; set; }
    public string BathroomCountKey { get; set; }
    public string MustToHaveKeys { get; set; }
    public string NewMustOptions { get; set; }
    public string NiceToHaveKeys { get; set; }
    public string NewNiceOptions { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public bool IsProvidedRegister { get; set; }
    public string StatusKey { get; set; }


    public static HomeSearchPreferenceLog AddLog(HomeSearchPreference arg) => new ()
    {
        CreatedByUserId = arg.CreatedByUserId,
        CreatedDate = arg.CreatedDate,
        DmlDate = arg.DmlDate,
        DmlType = arg.DmlType,
        DmlUserId = arg.DmlUserId,
        Email = arg.Email,
        HomeSearchPreferenceId = arg.Id,
        BedroomCountKey = arg.BedroomCountKey,
        BathroomCountKey = arg.BedroomCountKey,
        BuyingTimeframeKey = arg.BuyingTimeframeKey,
        HomeTypeKeys = arg.HomeTypeKeys,
        IsActive = arg.IsActive,
        IsProvidedRegister = arg.IsProvidedRegister,
        MaxPrice = arg.MaxPrice,
        MinPrice = arg.MinPrice,
        MustToHaveKeys = arg.MustToHaveKeys,
        Name = arg.Name,
        NewMustOptions = arg.NewMustOptions,
        NewNiceOptions = arg.NewNiceOptions,
        NiceToHaveKeys = arg.NiceToHaveKeys,
        Phone = arg.Phone,
        StatusKey = arg.StatusKey,
        WantToLiveInKeys = arg.WantToLiveInKeys,
        LogDate = DateTime.UtcNow
    };
}