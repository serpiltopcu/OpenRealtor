using OpenRealtor.Domain.Entities.Definitions;
using Shared.Dto;
using System.Globalization;
namespace OpenRealtor.Persistence.SeedData;
public static class DefinitionDetailSeed
{
    public static List<DefinitionDetail> Data()
    {
        return
        [
            #region user role (DefinitionKeyModel.UserRoleKey) -> 1..3
            new DefinitionDetail { Id = 1, DefinitionId = DefinitionKeyModel.UserRoleKey, Key = "Admin", Value = "Admin", Description = "Admin", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 2, DefinitionId = DefinitionKeyModel.UserRoleKey, Key = "Ag", Value = "Agent", Description = "Agent", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 3, DefinitionId = DefinitionKeyModel.UserRoleKey, Key = "C", Value = "Customer", Description = "Customer", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region user status (DefinitionKeyModel.UserStatusKey) -> 4..7
            new DefinitionDetail { Id = 4, DefinitionId = DefinitionKeyModel.UserStatusKey, Key = "A",  Value = "Active",  Description = "Active",  IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 5, DefinitionId = DefinitionKeyModel.UserStatusKey, Key = "P",  Value = "pending", Description = "pending", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 6, DefinitionId = DefinitionKeyModel.UserStatusKey, Key = "B",  Value = "banned",  Description = "banned",  IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 7, DefinitionId = DefinitionKeyModel.UserStatusKey, Key = "IA", Value = "InActive", Description = "inactive", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region property type (DefinitionKeyModel.PropertyTypeKey) -> 8..10
            new DefinitionDetail { Id = 8,  DefinitionId = DefinitionKeyModel.PropertyTypeKey, Key = "1", Value = "Home",      Description = "Home",       IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 9,  DefinitionId = DefinitionKeyModel.PropertyTypeKey, Key = "2", Value = "Apartment", Description = "Apartment",  IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 10, DefinitionId = DefinitionKeyModel.PropertyTypeKey, Key = "3", Value = "TownHouse", Description = "Town House", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region property listingtype (NOTE: DefinitionId=PropertyTypeKey) -> 11..12
            new DefinitionDetail { Id = 11, DefinitionId = DefinitionKeyModel.PropertyTypeKey, Key = "1", Value = "Agent", Description = "Agent", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 12, DefinitionId = DefinitionKeyModel.PropertyTypeKey, Key = "2", Value = "Owner", Description = "Owner", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region property listingstatus (DefinitionKeyModel.PropertyListingStatusKey) -> 13..14
            new DefinitionDetail { Id = 13, DefinitionId = DefinitionKeyModel.PropertyListingStatusKey, Key = "A",  Value = "Active",   Description = "active",   IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 14, DefinitionId = DefinitionKeyModel.PropertyListingStatusKey, Key = "IA", Value = "InActive", Description = "inactive", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region property status (DefinitionKeyModel.PropertyStatusKey) -> 15..16
            new DefinitionDetail { Id = 15, DefinitionId = DefinitionKeyModel.PropertyStatusKey, Key = "1", Value = "For_Sale", Description = "For Sale", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 16, DefinitionId = DefinitionKeyModel.PropertyStatusKey, Key = "2", Value = "Sold",     Description = "Sold",     IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region feature parameter (DefinitionKeyModel.FeatureParameterKey) -> 17..22
            new DefinitionDetail { Id = 17, DefinitionId = DefinitionKeyModel.FeatureParameterKey, Key = "GarageSpaces",     Value = "GarageSpaces",     Description = "Garage Spaces",        IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 18, DefinitionId = DefinitionKeyModel.FeatureParameterKey, Key = "HasPool",          Value = "HasPool",          Description = "Has Pool",             IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 19, DefinitionId = DefinitionKeyModel.FeatureParameterKey, Key = "HasFireplace",     Value = "HasFireplace",     Description = "Has Fireplace",        IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 20, DefinitionId = DefinitionKeyModel.FeatureParameterKey, Key = "HasBasement",      Value = "HasBasement",      Description = "Has Basement",         IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 21, DefinitionId = DefinitionKeyModel.FeatureParameterKey, Key = "AirConditioningType", Value = "AirConditioningType", Description = "Air Conditioning Type", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 22, DefinitionId = DefinitionKeyModel.FeatureParameterKey, Key = "HeatingType",      Value = "HeatingType",      Description = "Heating Type",         IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region DownPaymentTypeKey (DefinitionKeyModel.DownPaymentTypeKey) -> 23..24
            new DefinitionDetail { Id = 23, DefinitionId = DefinitionKeyModel.DownPaymentTypeKey, Key = "%", Value = "%", Description = "%", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 24, DefinitionId = DefinitionKeyModel.DownPaymentTypeKey, Key = "$", Value = "$", Description = "$", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region OfferStatusKey (DefinitionKeyModel.OfferStatusKey) -> 25..32
            new DefinitionDetail { Id = 25, DefinitionId = DefinitionKeyModel.OfferStatusKey, Key = "RC", Value = "Received",               Description = "Received",               IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 26, DefinitionId = DefinitionKeyModel.OfferStatusKey, Key = "S",  Value = "Submitted",              Description = "Submitted",              IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 27, DefinitionId = DefinitionKeyModel.OfferStatusKey, Key = "A",  Value = "Accepted",               Description = "Accepted",               IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 28, DefinitionId = DefinitionKeyModel.OfferStatusKey, Key = "AB", Value = "AcceptedAsBackup",       Description = "AcceptedAsBackup",       IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 29, DefinitionId = DefinitionKeyModel.OfferStatusKey, Key = "RJ", Value = "Rejected",               Description = "Rejected",               IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 30, DefinitionId = DefinitionKeyModel.OfferStatusKey, Key = "CO", Value = "CounterOffer",           Description = "CounterOffer",           IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 31, DefinitionId = DefinitionKeyModel.OfferStatusKey, Key = "D",  Value = "Draft",                  Description = "Draft",                  IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 32, DefinitionId = DefinitionKeyModel.OfferStatusKey, Key = "WCS",Value = "Waiting for Co-buyer’s Signature", Description = "Waiting for Co-buyer’s Signature", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region ContingencyTypeKey (DefinitionKeyModel.ContingencyTypeKey) -> 33..38
            new DefinitionDetail { Id = 33, DefinitionId = DefinitionKeyModel.ContingencyTypeKey, Key = "M",  Value = "Mortgage",        Description = "Mortgage",        IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 34, DefinitionId = DefinitionKeyModel.ContingencyTypeKey, Key = "I",  Value = "Inspection",      Description = "Inspection",      IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 35, DefinitionId = DefinitionKeyModel.ContingencyTypeKey, Key = "PI", Value = "Pest Inspection", Description = "Pest Inspection", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 36, DefinitionId = DefinitionKeyModel.ContingencyTypeKey, Key = "R",  Value = "Radon",           Description = "Radon",           IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 37, DefinitionId = DefinitionKeyModel.ContingencyTypeKey, Key = "D",  Value = "Delivered",       Description = "Delivered",       IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 38, DefinitionId = DefinitionKeyModel.ContingencyTypeKey, Key = "R",  Value = "Read",            Description = "Read",            IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region MessageStatusKey (DefinitionKeyModel.MessageStatusKey) -> 39
            new DefinitionDetail { Id = 39, DefinitionId = DefinitionKeyModel.MessageStatusKey, Key = "S", Value = "Send", Description = "Send", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region HomePreferenceOptionKey (DefinitionKeyModel.HomePreferenceOptionKey) -> 40..55
            new DefinitionDetail { Id = 40, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "01",  Value = "Garage",            Description = "Garage",            IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 41, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "02",  Value = "Pool",              Description = "Pool",              IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 42, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "03",  Value = "Outdoor Space",     Description = "Outdoor Space",     IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 43, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "04",  Value = "View",              Description = "View",              IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 44, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "05",  Value = "Central Air",       Description = "Central Air",       IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 45, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "06",  Value = "Finished Basement", Description = "Finished Basement", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 46, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "07",  Value = "Open Floor Plan",   Description = "Open Floor Plan",   IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 47, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "08",  Value = "Patio/Porch",       Description = "Patio/Porch",       IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 48, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "09",  Value = "Large Kitchen",     Description = "Large Kitchen",     IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 49, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "010", Value = "Hardwood Floor",    Description = "Hardwood Floor",    IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 50, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "011", Value = "Good School District", Description = "Good School District", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 51, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "012", Value = "Home Office",       Description = "Home Office",       IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 52, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "013", Value = "Fenced Backyard",   Description = "Fenced Backyard",   IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 53, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "014", Value = "Fireplace",         Description = "Fireplace",         IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 54, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "015", Value = "Recently Built",    Description = "Recently Built",    IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 55, DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey, Key = "016", Value = "No HOA",            Description = "No HOA",            IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region HomePreferenceBuyingTimeFrameKey -> 56..61
            new DefinitionDetail { Id = 56, DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, Key = "0",  Value = "I'm just exploring", Description = "I'm just exploring", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 57, DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, Key = "01", Value = "Within a month",   Description = "Within a month",   IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 58, DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, Key = "02", Value = "1-3 months",       Description = "1-3 months",       IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 59, DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, Key = "03", Value = "3-6 months",       Description = "3-6 months",       IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 60, DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, Key = "04", Value = "6-12 months",      Description = "6-12 months",      IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 61, DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey, Key = "05", Value = "12+ months",       Description = "12+ months",       IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region HomePreferenceHomeTypeKey -> 62..67
            new DefinitionDetail { Id = 62, DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey, Key = "1", Value = "House",        Description = "House",        IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 63, DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey, Key = "2", Value = "Condo/Co-op",  Description = "Condo/Co-op",  IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 64, DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey, Key = "3", Value = "Townhome",     Description = "Townhome",     IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 65, DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey, Key = "4", Value = "Lot/Land",     Description = "Lot/Land",     IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 66, DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey, Key = "5", Value = "Multi-family", Description = "Multi-family", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            new DefinitionDetail { Id = 67, DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey, Key = "5", Value = "Manufactured", Description = "Manufactured", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion

            #region HomePreferenceStatusKey -> 68
            new DefinitionDetail { Id = 68, DefinitionId = DefinitionKeyModel.HomePreferenceStatusKey, Key = "1", Value = "New", Description = "New", IsActive = true, DmlUserId = 1, DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None), DmlType = "I" },
            #endregion
        ];
    }
}
