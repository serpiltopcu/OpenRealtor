using System.Globalization;
using OpenRealtor.Domain.Entities.Definitions;
using Shared.Dto;

namespace OpenRealtor.Persistence.SeedData;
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
            #region DownPaymentTypeKey
              new DefinitionDetail()
            {
                Id = Guid.Parse("15a8197f-4874-4387-95b4-c55b1323c055"),
                DefinitionId = DefinitionKeyModel.DownPaymentTypeKey,
                Key = "%",
                Value = "%",
                Description = "%",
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
                Id = Guid.Parse("fa890078-f593-4cc4-83d0-ca2675db9d61"),
                DefinitionId = DefinitionKeyModel.DownPaymentTypeKey,
                Key = "$",
                Value = "$",
                Description = "$",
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
            #region OfferStatusKey
                new DefinitionDetail()
            {
                Id = Guid.Parse("0fb6b4cb-6608-4f56-a6e4-bb3204c6930d"),
                DefinitionId = DefinitionKeyModel.OfferStatusKey,
                Key = "Pending",
                Value = "Pending",
                Description = "Pending",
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
                Id = Guid.Parse("669d5182-3a9a-45e4-8f1b-b1214e4fb0ec"),
                DefinitionId = DefinitionKeyModel.OfferStatusKey,
                Key = "Accepted",
                Value = "Accepted",
                Description = "Accepted",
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
                Id = Guid.Parse("9003d91b-3d82-48a9-a8e8-60502a766e3d"),
                DefinitionId = DefinitionKeyModel.OfferStatusKey,
                Key = "Rejected",
                Value = "Rejected",
                Description = "Rejected",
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
                Id = Guid.Parse("b818f3da-338f-4e1e-b651-d44b13d8c699"),
                DefinitionId = DefinitionKeyModel.OfferStatusKey,
                Key = "Withdrawn",
                Value = "Withdrawn",
                Description = "Withdrawn",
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
            #region DownPaymentTypeKey
                new DefinitionDetail()
            {
                Id = Guid.Parse("4bda18f9-bcd4-48b8-a77b-2e4fb01bc81a"),
                DefinitionId = DefinitionKeyModel.ContingencyTypeKey,
                Key = "M",
                Value = "Mortgage",
                Description = "Mortgage",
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
                Id = Guid.Parse("3a689d1d-71ad-4b17-b865-ccc19e9024aa"),
                DefinitionId = DefinitionKeyModel.ContingencyTypeKey,
                Key = "I",
                Value = "Inspection",
                Description = "Inspection",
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
                Id = Guid.Parse("1d95bb0a-012c-4495-86be-cbc6d400cf2b"),
                DefinitionId = DefinitionKeyModel.ContingencyTypeKey,
                Key = "PI",
                Value = "Pest Inspection",
                Description = "Pest Inspection",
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
                Id = Guid.Parse("687d537f-5f84-421e-bec8-cd1877483c06"),
                DefinitionId = DefinitionKeyModel.ContingencyTypeKey,
                Key = "R",
                Value = "Radon",
                Description = "Radon",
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
            #region MessageStatusKey
                new DefinitionDetail()
            {
                Id = Guid.Parse("4060629c-8e71-4222-b693-19f5af5f67e7"),
                DefinitionId = DefinitionKeyModel.MessageStatusKey,
                Key = "S",
                Value = "Send",
                Description = "Send",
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
                Id = Guid.Parse("6ab186f2-421e-4ddc-992a-ba6ebb020571"),
                DefinitionId = DefinitionKeyModel.ContingencyTypeKey,
                Key = "D",
                Value = "Delivered",
                Description = "Delivered",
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
                Id = Guid.Parse("8e4ac985-659b-42d4-8cc3-474fe9ca3441"),
                DefinitionId = DefinitionKeyModel.ContingencyTypeKey,
                Key = "R",
                Value = "Read",
                Description = "Read",
                IsActive = true,
                DmlUserId = 1,
                DmlDate = DateTime.Parse(
                    "01.02.2025 09:00:00",
                    new CultureInfo("tr-TR"),
                    DateTimeStyles.None
                    ),
                DmlType = "I",
            }
            #endregion
        ];
    }
}

