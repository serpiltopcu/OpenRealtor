using Microsoft.VisualBasic;
using OpenRealtor.Domain.Entities.Definitions;
using Shared.Dto;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Persistence.SeedData;
public static class DefinitionSeed
{
    public static List<DefinitionLog> Data()
    {
        return
        [
            new DefinitionLog()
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
            new DefinitionLog()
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
            new DefinitionLog()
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
            new DefinitionLog()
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
            new DefinitionLog()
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
            new DefinitionLog()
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
            new DefinitionLog()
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
             new DefinitionLog()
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
            new DefinitionLog()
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
            new DefinitionLog()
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
            }
        ];
    }
}

