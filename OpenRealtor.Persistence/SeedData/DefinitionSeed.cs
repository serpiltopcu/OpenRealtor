using System.Globalization;
using OpenRealtor.Domain.Entities.Definitions;
using Shared.Dto;

namespace OpenRealtor.Persistence.SeedData;
public static class DefinitionSeed
{
    public static List<Definition> Data()
    {
        return
        [
            new Definition()
            {
                Id = DefinitionKeyModel.UserRoleKey,
                Value = "User_Role",
                Description = "Role of users",
                DmlUserId = 1,
                IsActive = true,
                DmlType = "I",
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.UserStatusKey,
                Value = "User_Status",
                Description = "Status of users",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.PropertyStatusKey,
                Value = "Property_Status_Key",
                Description = "Property status",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.PropertyTypeKey,
                Value = "Property_Type_Key",
                Description = "Property type",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.PropertyListingTypeKey,
                Value = "Property_Listening_Type_Key",
                Description = "Property listening type",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.PropertyListingStatusKey,
                Value = "Property_Listening_Status_Key",
                Description = "Property listening status",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.FeatureParameterKey,
                Value = "Feature_Parameter_Key",
                Description = "Feature Parameter",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
             new Definition()
            {
                Id = DefinitionKeyModel.OfferStatusKey,
                Value = "OfferStatusKey",
                Description = "OfferStatusKey",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.DownPaymentTypeKey,
                Value = "DownPaymentTypeKey",
                Description = "DownPaymentTypeKey",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.ContingencyTypeKey,
                Value = "ContingencyTypeKey",
                Description = "ContingencyTypeKey",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.MessageStatusKey,
                Value = "MessageStatusKey",
                Description = "MessageStatusKey",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.HomePreferenceHomeTypeKey,
                Value = "HomePreferenceHomeTypeKey",
                Description = "HomePreferenceHomeTypeKey",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.HomePreferenceOptionKey,
                Value = "HomePreferenceOptionKey",
                Description = "HomePreferenceOptionKey",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.HomePreferenceStatusKey,
                Value = "HomePreferenceStatusKey",
                Description = "HomePreferenceStatusKey",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            },
            new Definition()
            {
                Id = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey,
                Value = "HomePreferenceBuyingTimeFrameKey",
                Description = "HomePreferenceBuyingTimeFrameKey",
                DmlUserId = 1,
                DmlType = "I",
                IsActive = true,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    )
            }
        ];
    }
}

