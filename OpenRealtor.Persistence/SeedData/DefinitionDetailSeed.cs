using Microsoft.VisualBasic;
using OpenRealtor.Domain.Entities.Definition;
using Shared.Dto;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Domain.SeedData;
public static class DefinitionDetailSeed
{
    public static List<DefinitionDetail> Data()
    {
        return
        [
            #region user role
           new DefinitionDetail()
           {
               Id = Guid.Parse("f7b19ae4-285d-49d2-a0eb-27e905baa98e"),
               DefinitionId = DefinitionKeyModel.UserRoleKey,
               Key = "Admin",
               Value = "Admin",
               Description = "Admin",
               IsActive  =true,
               DmlUserId = 1,
               DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
               DmlType = "I",
           },
            new DefinitionDetail()
            {
                Id = Guid.Parse("fbbc3847-df64-4fd0-a0cc-c4c30e9401a6"),
                DefinitionId = DefinitionKeyModel.UserRoleKey,
                Key = "Ag",
                Value = "Agent",
                Description = "Agent",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("0140ffd6-4375-4e67-9df0-3a02a54d708e"),
                DefinitionId = DefinitionKeyModel.UserRoleKey,
                Key = "C",
                Value = "Customer",
                Description = "Customer",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            #endregion
            #region             user status
            new DefinitionDetail()
            {
                Id = Guid.Parse("4ff1cb90-69d8-464f-bf4b-c97ae4ccaad2"),
                DefinitionId = DefinitionKeyModel.UserStatusKey,
                Key = "A",
                Value = "Active",
                Description = "Active",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("c8b859c6-2300-4cf5-9db9-a612f1514d49"),
                DefinitionId = DefinitionKeyModel.UserStatusKey,
                Key = "P",
                Value = "pending",
                Description = "pending",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("84c22c9e-2ada-4cbb-8c34-39ab01eabcd9"),
                DefinitionId = DefinitionKeyModel.UserStatusKey,
                Key = "B",
                Value = "banned",
                Description = "banned",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("f202b9f5-e81a-48e3-a5da-51ed4b16277e"),
                DefinitionId = DefinitionKeyModel.UserStatusKey,
                Key = "IA",
                Value = "InActive",
                Description = "inactive",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            #endregion
            #region property type
            new DefinitionDetail()
            {
                Id = Guid.Parse("2189b085-39ac-46d9-b630-10506e17eef2"),
                DefinitionId = DefinitionKeyModel.PropertyTypeKey,
                Key = "1",
                Value = "Home",
                Description = "Home",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("677627a2-8520-4d68-9285-ed1c92281b17"),
                DefinitionId = DefinitionKeyModel.PropertyTypeKey,
                Key = "2",
                Value = "Apartment",
                Description = "Apartment",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("be3c1613-e0a6-439d-b532-4bd47103e7db"),
                DefinitionId = DefinitionKeyModel.PropertyTypeKey,
                Key = "3",
                Value = "TownHouse",
                Description = "Town House",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            #endregion
            #region property  listingtype
            new DefinitionDetail()
            {
                Id = Guid.Parse("bf11c9b3-3487-488d-987a-9969d18d4f50"),
                DefinitionId = DefinitionKeyModel.PropertyTypeKey,
                Key = "1",
                Value = "Agent",
                Description = "Agent",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("a8ef3490-12d5-49f7-a3cc-19332e9bcc75"),
                DefinitionId = DefinitionKeyModel.PropertyTypeKey,
                Key = "2",
                Value = "Owner",
                Description = "Owner",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            #endregion
            #region property  listingstatus
            new DefinitionDetail()
            {
                Id = Guid.Parse("d9093008-d22f-4817-8e94-8d3a53a46a80"),
                DefinitionId = DefinitionKeyModel.PropertyListingStatusKey,
                Key = "A",
                Value = "Active",
                Description = "active",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("4549a1da-a39a-41a2-b6a4-4d9bffc48b1e"),
                DefinitionId = DefinitionKeyModel.PropertyListingStatusKey,
                Key = "IA",
                Value = "InActive",
                Description = "inactive",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            #endregion
            #region property  status
            new DefinitionDetail()
            {
                Id = Guid.Parse("9e3fe891-6735-4afe-8f51-1ca1143cb56f"),
                DefinitionId = DefinitionKeyModel.PropertyStatusKey,
                Key = "1",
                Value = "For_Sale",
                Description = "For Sale",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("0ad77362-2e66-4e30-b78b-4923f6dc9806"),
                DefinitionId = DefinitionKeyModel.PropertyStatusKey,
                Key = "2",
                Value = "Sold",
                Description = "Sold",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            #endregion
            #region feature paramater
            new DefinitionDetail()
            {
                Id = Guid.Parse("9f748544-5ffc-435b-be9a-4697b33b7b81"),
                DefinitionId = DefinitionKeyModel.FeatureParameterKey,
                Key = "GarageSpaces",
                Value = "GarageSpaces",
                Description = "Garage Spaces",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("23f1fc3f-0752-43ca-a7ac-5ca338fa9037"),
                DefinitionId = DefinitionKeyModel.FeatureParameterKey,
                Key = "HasPool",
                Value = "HasPool",
                Description = "Has Pool",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("10b14ba0-a85f-462a-a497-30517ce9701e"),
                DefinitionId = DefinitionKeyModel.FeatureParameterKey,
                Key = "HasFireplace",
                Value = "HasFireplace",
                Description = "Has Fireplace",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("5efca0e5-6085-4916-a0ab-8985bbf6e107"),
                DefinitionId = DefinitionKeyModel.FeatureParameterKey,
                Key = "HasBasement",
                Value = "HasBasement",
                Description = "Has Basement",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("9f46b941-1308-4a69-bb21-a0dce4c1b434"),
                DefinitionId = DefinitionKeyModel.FeatureParameterKey,
                Key = "AirConditioningType",
                Value = "AirConditioningType",
                Description = "Air Conditioning Type",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            new DefinitionDetail()
            {
                Id = Guid.Parse("723d2464-b8aa-4a5a-b10f-dbe42d479326"),
                DefinitionId = DefinitionKeyModel.FeatureParameterKey,
                Key = "HeatingType",
                Value = "HeatingType",
                Description = "Heating Type",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            },
            #endregion
        ];
    }
}

