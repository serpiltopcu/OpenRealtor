using OpenRealtor.Domain.Entities.Definitions;
using Shared.Dto;
using System.Collections.Generic;
using System.Globalization;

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
                Key = "RC",
                Value = "Received",
                Description = "Received",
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
                Key = "S",
                Value = "Submitted",
                Description = "Submitted",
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
                Key = "A",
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
                Id = Guid.Parse("6bc6931e-9746-4f4e-8e64-e4e862a9a630"),
                DefinitionId = DefinitionKeyModel.OfferStatusKey,
                Key = "AB",
                Value = "AcceptedAsBackup",
                Description = "AcceptedAsBackup",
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
                Key = "RJ",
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
                Id = Guid.Parse("d86fbf95-8421-446f-9a17-bcfe8fedf214"),
                DefinitionId = DefinitionKeyModel.OfferStatusKey,
                Key = "CO",
                Value = "CounterOffer",
                Description = "CounterOffer",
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
                Id = Guid.Parse("d7729dda-7b88-4917-abac-969c09ae1628"),
                DefinitionId = DefinitionKeyModel.OfferStatusKey,
                Key = "D",
                Value = "Draft",
                Description = "Draft",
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
                Id = Guid.Parse("487391d9-be0a-4a19-ad0c-6ec4c8f83a26"),
                DefinitionId = DefinitionKeyModel.OfferStatusKey,
                Key = "WCS",
                Value = "Waiting for Co-buyer’s Signature",
                Description = "Waiting for Co-buyer’s Signature",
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
            },
                #endregion
#region HomePreferenceOptionKey
    new DefinitionDetail
    {
        Id = Guid.Parse("b50c98c4-b00c-4bc8-8d3b-736c4982d72a"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "01",
        Value = "Garage",
        Description = "Garage",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("1ac3b572-5d4a-4f83-8b9a-c1c8dc4ae295"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "02",
        Value = "Pool",
        Description = "Pool",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("b3a7af3a-74f0-4b3d-a7e7-8856805dff66"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "03",
        Value = "Outdoor Space",
        Description = "Outdoor Space",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("d48c35a2-3f0b-4b86-b6b7-5d52e6ad653d"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "04",
        Value = "View",
        Description = "View",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("92a63c12-882b-4dd4-9ae2-02a582b04865"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "05",
        Value = "Central Air",
        Description = "Central Air",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("4ab03f8c-f391-4e5b-9ff9-264cca3f6b8e"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "06",
        Value = "Finished Basement",
        Description = "Finished Basement",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("c92dd29e-0d8a-4a5f-a31e-72b7a9c1dd1b"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "07",
        Value = "Open Floor Plan",
        Description = "Open Floor Plan",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("abef4391-0e90-4d91-95c2-46db8da0a115"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "08",
        Value = "Patio/Porch",
        Description = "Patio/Porch",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("7ebcfd83-3b2d-42c3-9205-30cf64637ce5"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "09",
        Value = "Large Kitchen",
        Description = "Large Kitchen",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("c6486e69-75c7-4034-bfe0-7d89ef1fbb2f"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "010",
        Value = "Hardwood Floor",
        Description = "Hardwood Floor",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("b74b230d-1b50-4a3b-b69e-ff3fb7ea2c6c"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "011",
        Value = "Good School District",
        Description = "Good School District",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("2e3828e0-c173-4c42-808b-4894f7be6d90"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "012",
        Value = "Home Office",
        Description = "Home Office",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("8e00d44a-00f8-445a-8bdf-73b0a82f2d10"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "013",
        Value = "Fenced Backyard",
        Description = "Fenced Backyard",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("f2a5ad52-6387-44d4-8e14-c6595ab4fdf4"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "014",
        Value = "Fireplace",
        Description = "Fireplace",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("e83ac68c-798a-4a3f-9314-8bb7bb4ee97f"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "015",
        Value = "Recently Built",
        Description = "Recently Built",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("cb310ca1-df0b-4ef5-833d-96a95cb9c9d8"),
        DefinitionId = DefinitionKeyModel.HomePreferenceOptionKey,
        Key = "016",
        Value = "No HOA",
        Description = "No HOA",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },

        #endregion
        #region HomePreferenceBuyingTimeFrameKey
        new DefinitionDetail()
            {
                Id = Guid.Parse("8bf4c793-e9f9-41a4-b0fb-4b645d92a1ad"),
                DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey,
                Key = "0",
                Value = "I'm just exploring",
                Description = "I'm just exploring",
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
                Id = Guid.Parse("9392a3ce-781a-43f0-ad0b-3fb8a194cfce"),
                DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey,
                Key = "01",
                Value = "Within a month",
                Description = "Within a month",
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
                Id = Guid.Parse("71d06b9a-638c-45e2-b5d4-3910c78a9dcb"),
                DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey,
                Key = "02",
                Value = "1-3 months",
                Description = "1-3 months",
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
                Id = Guid.Parse("6723f442-1d8b-48e6-b7c3-e42a6355cea1"),
                DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey,
                Key = "03",
                Value = "3-6 months",
                Description = "3-6 months",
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
                Id = Guid.Parse("22281c70-0b17-4b4c-88b9-335a46291865"),
                DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey,
                Key = "04",
                Value = "6-12 months",
                Description = "6-12 months",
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
                Id = Guid.Parse("67117171-06ca-416b-a48d-e472b41ccb8b"),
                DefinitionId = DefinitionKeyModel.HomePreferenceBuyingTimeFrameKey,
                Key = "05",
                Value = "12+ months",
                Description = "12+ months",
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
            #region HomePreferenceHomeTypeKey
             new DefinitionDetail
    {
        Id = Guid.Parse("a6b7ec5f-1329-4a6e-b54a-d56e44799d36"),
        DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey,
        Key = "1",
        Value = "House",
        Description = "House",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("21b50357-11d0-4422-90bc-5a2f72809e61"),
        DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey,
        Key = "2",
        Value = "Condo/Co-op",
        Description = "Condo/Co-op",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("0a13956b-51c6-4a3f-b41a-948b4e99ad7e"),
        DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey,
        Key = "3",
        Value = "Townhome",
        Description = "Townhome",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("7f36c49a-beb3-4cd8-bc72-b2df92ab2df2"),
        DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey,
        Key = "4",
        Value = "Lot/Land",
        Description = "Lot/Land",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("0a177a64-c329-4df4-9352-f18b8a5eab52"),
        DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey,
        Key = "5",
        Value = "Multi-family",
        Description = "Multi-family",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
    new DefinitionDetail
    {
        Id = Guid.Parse("334b03dc-623e-4058-85fd-f61ae85d5cba"),
        DefinitionId = DefinitionKeyModel.HomePreferenceHomeTypeKey,
        Key = "5",
        Value = "Manufactured",
        Description = "Manufactured",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
            #endregion
    #region HomePreferenceStatusKey
      new DefinitionDetail
    {
        Id = Guid.Parse("1b683c10-907c-4fc0-9997-a8445df1ff33"),
        DefinitionId = DefinitionKeyModel.HomePreferenceStatusKey,
        Key = "1",
        Value = "New",
        Description = "New",
        IsActive = true,
        DmlUserId = 1,
        DmlDate = DateTime.Parse("01.02.2025 09:00:00", new CultureInfo("tr-TR"), DateTimeStyles.None),
        DmlType = "I",
    },
#endregion
        ];
    }
}

