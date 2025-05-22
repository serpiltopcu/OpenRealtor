using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AgentLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    Phone = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    OfficeName = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    MlsId = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgentLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactRequests",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    Message = table.Column<string>(type: "NVARCHAR(2000)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(20)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DefinitionDetailLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Value = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(250)", nullable: true),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefinitionDetailLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DefinitionLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(250)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefinitionLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Definitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(250)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Definitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EscalationClauseLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    MaximumOfferPrice = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    IncrementAmount = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalationClauseLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FavouriteDetailLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FavouriteId = table.Column<long>(type: "bigint", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavouriteDetailLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FavouriteLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavouriteLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GuideDetailAttachmentLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideDetailId = table.Column<long>(type: "bigint", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileSize = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DmlType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LogType = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideDetailAttachmentLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GuideDetailLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DmlType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LogType = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideDetailLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GuideLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DmlType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LogType = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Guides",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guides", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomeSearchPreferenceLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HomeSearchPreferenceId = table.Column<int>(type: "INT", nullable: false),
                    PriceMin = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    PriceMax = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    HomeTypeSingle = table.Column<bool>(type: "bit", nullable: false),
                    HomeTypeCombo = table.Column<bool>(type: "bit", nullable: false),
                    HomeTypeMulti = table.Column<bool>(type: "bit", nullable: false),
                    BuyingTimelineKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    PreferredCities = table.Column<string>(type: "NVARCHAR(2000)", nullable: false),
                    BedroomCount = table.Column<string>(type: "NVARCHAR(10)", nullable: false),
                    MustHaves = table.Column<string>(type: "NVARCHAR(2000)", nullable: false),
                    NiceToHaves = table.Column<string>(type: "NVARCHAR(2000)", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ReferralSourceKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeSearchPreferenceLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomeSearchPreferences",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PriceMin = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    PriceMax = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    HomeTypeSingle = table.Column<bool>(type: "bit", nullable: false),
                    HomeTypeCombo = table.Column<bool>(type: "bit", nullable: false),
                    HomeTypeMulti = table.Column<bool>(type: "bit", nullable: false),
                    BuyingTimelineKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    PreferredCities = table.Column<string>(type: "NVARCHAR(2000)", nullable: false),
                    BedroomCount = table.Column<string>(type: "NVARCHAR(10)", nullable: false),
                    MustHaves = table.Column<string>(type: "NVARCHAR(2000)", nullable: false),
                    NiceToHaves = table.Column<string>(type: "NVARCHAR(2000)", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ReferralSourceKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeSearchPreferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfferContingencyLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    TypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    IsSelect = table.Column<bool>(type: "bit", nullable: false),
                    Address = table.Column<string>(type: "NVARCHAR(300)", nullable: false),
                    FromDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    ToDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    DefectAllowance = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    IsDefectAllowance = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferContingencyLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfferDetailLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    LoanApplicationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LoanCommitmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionRevokeDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DefectAllowanceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PestInspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PestInspectionRevokeDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DmlType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LogType = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferDetailLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfferDocumentLog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    File = table.Column<byte[]>(type: "VARBINARY(MAX)", nullable: false),
                    ContentType = table.Column<string>(type: "NVARCHAR(20)", nullable: false),
                    FileName = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    DocumentTypeKey = table.Column<string>(type: "NVARCHAR(20)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferDocumentLog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfferLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<int>(type: "INT", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    PropertyAddress = table.Column<string>(type: "NVARCHAR(300)", nullable: false),
                    PropertyUsingType = table.Column<string>(type: "NVARCHAR(30)", nullable: false),
                    PurchasePrice = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    OfferValidityDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    UseLoan = table.Column<bool>(type: "bit", nullable: false),
                    DownPaymentTypeKey = table.Column<string>(type: "NVARCHAR(30)", nullable: false),
                    DownPayment = table.Column<int>(type: "INT", nullable: false),
                    InitialDeposit = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    AdditionalDeposit = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    PSSignDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    ClosingDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: true),
                    WillBuyWithSomeoneElse = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfferPreparationStatusLog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    HasPreApproval = table.Column<bool>(type: "bit", nullable: false),
                    HasInitialDeposit = table.Column<bool>(type: "bit", nullable: false),
                    HideOfferPage = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferPreparationStatusLog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertiesLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    Price = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    TypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ListingStatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ListingTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    AgentId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertiesLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyAddressLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    Address = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    City = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    State = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ZipCode = table.Column<string>(type: "NVARCHAR(20)", nullable: false),
                    Country = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAddressLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyDetailLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    TotalBedrooms = table.Column<short>(type: "smallint", nullable: false),
                    TotalFullBathrooms = table.Column<short>(type: "smallint", nullable: false),
                    TotalHalfBathrooms = table.Column<short>(type: "smallint", nullable: false),
                    LotSize = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    SquareSize = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyDetailLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyFeatureLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    ParameterKey = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ParameterValue = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyFeatureLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyLocationLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    Lat = table.Column<decimal>(type: "DECIMAL(10,7)", nullable: false),
                    Lng = table.Column<decimal>(type: "DECIMAL(10,7)", nullable: false),
                    Country = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    City = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyLocationLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TourRequestLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Note = table.Column<string>(type: "NVARCHAR(2000)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourRequestLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    LastName = table.Column<string>(type: "NVARCHAR(100)", nullable: true),
                    Email = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Password = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "NVARCHAR(15)", nullable: true),
                    RoleTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: true),
                    Address = table.Column<string>(type: "NVARCHAR(300)", nullable: true),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    LastName = table.Column<string>(type: "NVARCHAR(100)", nullable: true),
                    Email = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Password = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "NVARCHAR(15)", nullable: true),
                    RoleTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: true),
                    Address = table.Column<string>(type: "NVARCHAR(300)", nullable: true),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DefinitionDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Value = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(250)", nullable: true),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefinitionDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DefinitionDetails_Definitions_DefinitionId",
                        column: x => x.DefinitionId,
                        principalTable: "Definitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GuideDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    Icon = table.Column<string>(type: "NVARCHAR(100)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuideDetails_Guides_GuideId",
                        column: x => x.GuideId,
                        principalTable: "Guides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmailHistories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderEmail = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    RecipientEmail = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    Subject = table.Column<string>(type: "NVARCHAR(500)", nullable: true),
                    Body = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ErrorMessage = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    SentDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    AttachmentUrls = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Favourites",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    UserId1 = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favourites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favourites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favourites_Users_UserId1",
                        column: x => x.UserId1,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OfferPreparationStatuses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    HasPreApproval = table.Column<bool>(type: "bit", nullable: false),
                    HasInitialDeposit = table.Column<bool>(type: "bit", nullable: false),
                    HideOfferPage = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferPreparationStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferPreparationStatuses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Properties",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    Price = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    TypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ListingStatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ListingTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    AgentId = table.Column<long>(type: "bigint", nullable: true),
                    MlsId = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Properties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Properties_Users_AgentId",
                        column: x => x.AgentId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SmsValidation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Code = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Message = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmsValidation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SmsValidation_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTokenLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    LoginDate = table.Column<DateTime>(type: "DATETIME2(7)", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "DATETIME2(7)", nullable: false),
                    DeviceId = table.Column<string>(type: "NVARCHAR(150)", nullable: true),
                    TokenCode = table.Column<string>(type: "NVARCHAR(150)", nullable: false),
                    Language = table.Column<string>(type: "NVARCHAR(50)", nullable: true),
                    ClientIp = table.Column<string>(type: "NVARCHAR(100)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokenLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserTokenLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GuideDetailAttachments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideDetailId = table.Column<long>(type: "bigint", nullable: false),
                    FileName = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    FileUrl = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    FileType = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    FileSize = table.Column<byte[]>(type: "VARBINARY(MAX)", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideDetailAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuideDetailAttachments_GuideDetails_GuideDetailId",
                        column: x => x.GuideDetailId,
                        principalTable: "GuideDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FavouriteDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FavouriteId = table.Column<long>(type: "bigint", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavouriteDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FavouriteDetails_Favourites_FavouriteId",
                        column: x => x.FavouriteId,
                        principalTable: "Favourites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FavouriteDetails_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    SenderId = table.Column<long>(type: "bigint", nullable: false),
                    ReceiverId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Messages_Users_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Messages_Users_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    PropertyAddress = table.Column<string>(type: "NVARCHAR(300)", nullable: false),
                    PropertyUsingType = table.Column<string>(type: "NVARCHAR(30)", nullable: false),
                    PurchasePrice = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    OfferValidityDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    UseLoan = table.Column<bool>(type: "bit", nullable: false),
                    DownPaymentTypeKey = table.Column<string>(type: "NVARCHAR(30)", nullable: false),
                    DownPayment = table.Column<int>(type: "INT", nullable: false),
                    InitialDeposit = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    AdditionalDeposit = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    PSSignDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    ClosingDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: true),
                    WillBuyWithSomeoneElse = table.Column<bool>(type: "bit", nullable: false),
                    UserId1 = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Offers_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Users_UserId1",
                        column: x => x.UserId1,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PropertyAddresses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    Address = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    City = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    State = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ZipCode = table.Column<string>(type: "NVARCHAR(20)", nullable: false),
                    Country = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAddresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyAddresses_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyAttachments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    Url = table.Column<string>(type: "NVARCHAR(2000)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyAttachments_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    TotalBedrooms = table.Column<short>(type: "smallint", nullable: false),
                    TotalFullBathrooms = table.Column<short>(type: "smallint", nullable: false),
                    TotalHalfBathrooms = table.Column<short>(type: "smallint", nullable: false),
                    LotSize = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    SquareSize = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyDetails_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyFeatures",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    ParameterKey = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ParameterValue = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyFeatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyFeatures_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyLocations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    Lat = table.Column<decimal>(type: "DECIMAL(10,7)", nullable: false),
                    Lng = table.Column<decimal>(type: "DECIMAL(10,7)", nullable: false),
                    Country = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    City = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyLocations_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TourRequests",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Note = table.Column<string>(type: "NVARCHAR(2000)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TourRequests_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TourRequests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MessageDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageId = table.Column<long>(type: "bigint", nullable: false),
                    FromUserId = table.Column<long>(type: "bigint", nullable: false),
                    ToUserId = table.Column<long>(type: "bigint", nullable: false),
                    Text = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(10)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(7)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(7)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessageDetails_Messages_MessageId",
                        column: x => x.MessageId,
                        principalTable: "Messages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MessageDetails_Users_FromUserId",
                        column: x => x.FromUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MessageDetails_Users_ToUserId",
                        column: x => x.ToUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CoBuyers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    FirstName = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    LastName = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    IsSameAddressWithBuyer = table.Column<bool>(type: "bit", nullable: false),
                    Address = table.Column<string>(type: "NVARCHAR(300)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    OfferId1 = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoBuyers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoBuyers_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CoBuyers_Offers_OfferId1",
                        column: x => x.OfferId1,
                        principalTable: "Offers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EscalationClauses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    MaximumOfferPrice = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    IncrementAmount = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    OfferId1 = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscalationClauses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EscalationClauses_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EscalationClauses_Offers_OfferId1",
                        column: x => x.OfferId1,
                        principalTable: "Offers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OfferContingencies",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    TypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    IsSelect = table.Column<bool>(type: "bit", nullable: false),
                    Address = table.Column<string>(type: "NVARCHAR(300)", nullable: false),
                    FromDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    ToDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    DefectAllowance = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    IsDefectAllowance = table.Column<bool>(type: "bit", nullable: false),
                    OfferId1 = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferContingencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferContingencies_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OfferContingencies_Offers_OfferId1",
                        column: x => x.OfferId1,
                        principalTable: "Offers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OfferDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    File = table.Column<byte[]>(type: "VARBINARY(MAX)", nullable: false),
                    ContentType = table.Column<string>(type: "NVARCHAR(20)", nullable: false),
                    FileName = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    DocumentTypeKey = table.Column<string>(type: "NVARCHAR(20)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    OfferId1 = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferDocuments_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OfferDocuments_Offers_OfferId1",
                        column: x => x.OfferId1,
                        principalTable: "Offers",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "DefinitionDetailLogs",
                columns: new[] { "Id", "DefinitionId", "Description", "DmlDate", "DmlType", "DmlUserId", "IsActive", "Key", "Order", "Value" },
                values: new object[,]
                {
                    { new Guid("0140ffd6-4375-4e67-9df0-3a02a54d708e"), new Guid("5ff7dba7-7a23-400c-ac28-4291dbdf4cbb"), "Customer", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "C", (short)0, "Customer" },
                    { new Guid("0ad77362-2e66-4e30-b78b-4923f6dc9806"), new Guid("ea8c3d59-2397-4866-b16b-20e3f2136b7a"), "Sold", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "2", (short)0, "Sold" },
                    { new Guid("0fb6b4cb-6608-4f56-a6e4-bb3204c6930d"), new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "Pending", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Pending", (short)0, "Pending" },
                    { new Guid("10b14ba0-a85f-462a-a497-30517ce9701e"), new Guid("2ac12014-e27c-4c17-abab-bfa0c6667026"), "Has Fireplace", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HasFireplace", (short)0, "HasFireplace" },
                    { new Guid("15a8197f-4874-4387-95b4-c55b1323c055"), new Guid("9d17f8be-e750-4f82-9697-817797ab92bd"), "%", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "%", (short)0, "%" },
                    { new Guid("1d95bb0a-012c-4495-86be-cbc6d400cf2b"), new Guid("0025fc87-231c-4a59-9396-512147e44cb8"), "Pest Inspection", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "PI", (short)0, "Pest Inspection" },
                    { new Guid("2189b085-39ac-46d9-b630-10506e17eef2"), new Guid("1345d5d3-d357-4e8c-ab9e-d0109df13d8f"), "Home", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "1", (short)0, "Home" },
                    { new Guid("23f1fc3f-0752-43ca-a7ac-5ca338fa9037"), new Guid("2ac12014-e27c-4c17-abab-bfa0c6667026"), "Has Pool", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HasPool", (short)0, "HasPool" },
                    { new Guid("3a689d1d-71ad-4b17-b865-ccc19e9024aa"), new Guid("0025fc87-231c-4a59-9396-512147e44cb8"), "Inspection", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "I", (short)0, "Inspection" },
                    { new Guid("4060629c-8e71-4222-b693-19f5af5f67e7"), new Guid("b35277ba-1448-4612-aba0-92a95b31f32a"), "Send", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "S", (short)0, "Send" },
                    { new Guid("4549a1da-a39a-41a2-b6a4-4d9bffc48b1e"), new Guid("fece1639-b07c-46df-a5ba-714322fc4905"), "inactive", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "IA", (short)0, "InActive" },
                    { new Guid("4bda18f9-bcd4-48b8-a77b-2e4fb01bc81a"), new Guid("0025fc87-231c-4a59-9396-512147e44cb8"), "Mortgage", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "M", (short)0, "Mortgage" },
                    { new Guid("4ff1cb90-69d8-464f-bf4b-c97ae4ccaad2"), new Guid("2e7597ab-7cfc-4492-b8b2-30256e239ac7"), "Active", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "A", (short)0, "Active" },
                    { new Guid("5efca0e5-6085-4916-a0ab-8985bbf6e107"), new Guid("2ac12014-e27c-4c17-abab-bfa0c6667026"), "Has Basement", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HasBasement", (short)0, "HasBasement" },
                    { new Guid("669d5182-3a9a-45e4-8f1b-b1214e4fb0ec"), new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "Accepted", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Accepted", (short)0, "Accepted" },
                    { new Guid("677627a2-8520-4d68-9285-ed1c92281b17"), new Guid("1345d5d3-d357-4e8c-ab9e-d0109df13d8f"), "Apartment", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "2", (short)0, "Apartment" },
                    { new Guid("687d537f-5f84-421e-bec8-cd1877483c06"), new Guid("0025fc87-231c-4a59-9396-512147e44cb8"), "Radon", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "R", (short)0, "Radon" },
                    { new Guid("6ab186f2-421e-4ddc-992a-ba6ebb020571"), new Guid("0025fc87-231c-4a59-9396-512147e44cb8"), "Delivered", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "D", (short)0, "Delivered" },
                    { new Guid("723d2464-b8aa-4a5a-b10f-dbe42d479326"), new Guid("2ac12014-e27c-4c17-abab-bfa0c6667026"), "Heating Type", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HeatingType", (short)0, "HeatingType" },
                    { new Guid("84c22c9e-2ada-4cbb-8c34-39ab01eabcd9"), new Guid("2e7597ab-7cfc-4492-b8b2-30256e239ac7"), "banned", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "B", (short)0, "banned" },
                    { new Guid("8e4ac985-659b-42d4-8cc3-474fe9ca3441"), new Guid("0025fc87-231c-4a59-9396-512147e44cb8"), "Read", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "R", (short)0, "Read" },
                    { new Guid("9003d91b-3d82-48a9-a8e8-60502a766e3d"), new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "Rejected", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Rejected", (short)0, "Rejected" },
                    { new Guid("9e3fe891-6735-4afe-8f51-1ca1143cb56f"), new Guid("ea8c3d59-2397-4866-b16b-20e3f2136b7a"), "For Sale", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "1", (short)0, "For_Sale" },
                    { new Guid("9f46b941-1308-4a69-bb21-a0dce4c1b434"), new Guid("2ac12014-e27c-4c17-abab-bfa0c6667026"), "Air Conditioning Type", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "AirConditioningType", (short)0, "AirConditioningType" },
                    { new Guid("9f748544-5ffc-435b-be9a-4697b33b7b81"), new Guid("2ac12014-e27c-4c17-abab-bfa0c6667026"), "Garage Spaces", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "GarageSpaces", (short)0, "GarageSpaces" },
                    { new Guid("a8ef3490-12d5-49f7-a3cc-19332e9bcc75"), new Guid("1345d5d3-d357-4e8c-ab9e-d0109df13d8f"), "Owner", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "2", (short)0, "Owner" },
                    { new Guid("b818f3da-338f-4e1e-b651-d44b13d8c699"), new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "Withdrawn", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Withdrawn", (short)0, "Withdrawn" },
                    { new Guid("be3c1613-e0a6-439d-b532-4bd47103e7db"), new Guid("1345d5d3-d357-4e8c-ab9e-d0109df13d8f"), "Town House", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "3", (short)0, "TownHouse" },
                    { new Guid("bf11c9b3-3487-488d-987a-9969d18d4f50"), new Guid("1345d5d3-d357-4e8c-ab9e-d0109df13d8f"), "Agent", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "1", (short)0, "Agent" },
                    { new Guid("c8b859c6-2300-4cf5-9db9-a612f1514d49"), new Guid("2e7597ab-7cfc-4492-b8b2-30256e239ac7"), "pending", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "P", (short)0, "pending" },
                    { new Guid("d9093008-d22f-4817-8e94-8d3a53a46a80"), new Guid("fece1639-b07c-46df-a5ba-714322fc4905"), "active", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "A", (short)0, "Active" },
                    { new Guid("f202b9f5-e81a-48e3-a5da-51ed4b16277e"), new Guid("2e7597ab-7cfc-4492-b8b2-30256e239ac7"), "inactive", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "IA", (short)0, "InActive" },
                    { new Guid("f7b19ae4-285d-49d2-a0eb-27e905baa98e"), new Guid("5ff7dba7-7a23-400c-ac28-4291dbdf4cbb"), "Admin", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Admin", (short)0, "Admin" },
                    { new Guid("fa890078-f593-4cc4-83d0-ca2675db9d61"), new Guid("9d17f8be-e750-4f82-9697-817797ab92bd"), "$", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "$", (short)0, "$" },
                    { new Guid("fbbc3847-df64-4fd0-a0cc-c4c30e9401a6"), new Guid("5ff7dba7-7a23-400c-ac28-4291dbdf4cbb"), "Agent", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Ag", (short)0, "Agent" }
                });

            migrationBuilder.InsertData(
                table: "DefinitionLogs",
                columns: new[] { "Id", "Description", "DmlDate", "DmlType", "DmlUserId", "IsActive", "Value" },
                values: new object[,]
                {
                    { new Guid("0025fc87-231c-4a59-9396-512147e44cb8"), "ContingencyTypeKey", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "ContingencyTypeKey" },
                    { new Guid("1345d5d3-d357-4e8c-ab9e-d0109df13d8f"), "Property type", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Property_Type_Key" },
                    { new Guid("2ac12014-e27c-4c17-abab-bfa0c6667026"), "Feature Parameter", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Feature_Parameter_Key" },
                    { new Guid("2ce179b8-2602-46ea-9ea7-bb9c0dcaa821"), "Property listening type", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Property_Listening_Type_Key" },
                    { new Guid("2e7597ab-7cfc-4492-b8b2-30256e239ac7"), "Status of users", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "User_Status" },
                    { new Guid("5ff7dba7-7a23-400c-ac28-4291dbdf4cbb"), "Role of users", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "User_Role" },
                    { new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "OfferStatusKey", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "OfferStatusKey" },
                    { new Guid("9d17f8be-e750-4f82-9697-817797ab92bd"), "DownPaymentTypeKey", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "DownPaymentTypeKey" },
                    { new Guid("b35277ba-1448-4612-aba0-92a95b31f32a"), "MessageStatusKey", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "MessageStatusKey" },
                    { new Guid("ea8c3d59-2397-4866-b16b-20e3f2136b7a"), "Property status", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Property_Status_Key" },
                    { new Guid("fece1639-b07c-46df-a5ba-714322fc4905"), "Property listening status", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Property_Listening_Status_Key" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CoBuyers_OfferId",
                table: "CoBuyers",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_CoBuyers_OfferId1",
                table: "CoBuyers",
                column: "OfferId1",
                unique: true,
                filter: "[OfferId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DefinitionDetails_DefinitionId",
                table: "DefinitionDetails",
                column: "DefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailHistories_UserId",
                table: "EmailHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalationClauses_OfferId",
                table: "EscalationClauses",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_EscalationClauses_OfferId1",
                table: "EscalationClauses",
                column: "OfferId1",
                unique: true,
                filter: "[OfferId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FavouriteDetails_FavouriteId",
                table: "FavouriteDetails",
                column: "FavouriteId");

            migrationBuilder.CreateIndex(
                name: "IX_FavouriteDetails_PropertyId",
                table: "FavouriteDetails",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId",
                table: "Favourites",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId1",
                table: "Favourites",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_GuideDetailAttachments_GuideDetailId",
                table: "GuideDetailAttachments",
                column: "GuideDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_GuideDetails_GuideId",
                table: "GuideDetails",
                column: "GuideId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageDetails_FromUserId",
                table: "MessageDetails",
                column: "FromUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageDetails_MessageId",
                table: "MessageDetails",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageDetails_ToUserId",
                table: "MessageDetails",
                column: "ToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_PropertyId",
                table: "Messages",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ReceiverId",
                table: "Messages",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderId",
                table: "Messages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferContingencies_OfferId",
                table: "OfferContingencies",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferContingencies_OfferId1",
                table: "OfferContingencies",
                column: "OfferId1");

            migrationBuilder.CreateIndex(
                name: "IX_OfferDocuments_OfferId",
                table: "OfferDocuments",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferDocuments_OfferId1",
                table: "OfferDocuments",
                column: "OfferId1");

            migrationBuilder.CreateIndex(
                name: "IX_OfferPreparationStatuses_UserId",
                table: "OfferPreparationStatuses",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Offers_PropertyId",
                table: "Offers",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_UserId",
                table: "Offers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_UserId1",
                table: "Offers",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_AgentId",
                table: "Properties",
                column: "AgentId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAddresses_PropertyId",
                table: "PropertyAddresses",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAttachments_PropertyId",
                table: "PropertyAttachments",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyDetails_PropertyId",
                table: "PropertyDetails",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeatures_PropertyId",
                table: "PropertyFeatures",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyLocations_PropertyId",
                table: "PropertyLocations",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsValidation_UserId",
                table: "SmsValidation",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TourRequests_PropertyId",
                table: "TourRequests",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_TourRequests_UserId",
                table: "TourRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTokenLogs_UserId",
                table: "UserTokenLogs",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgentLogs");

            migrationBuilder.DropTable(
                name: "CoBuyers");

            migrationBuilder.DropTable(
                name: "ContactRequests");

            migrationBuilder.DropTable(
                name: "DefinitionDetailLogs");

            migrationBuilder.DropTable(
                name: "DefinitionDetails");

            migrationBuilder.DropTable(
                name: "DefinitionLogs");

            migrationBuilder.DropTable(
                name: "EmailHistories");

            migrationBuilder.DropTable(
                name: "EscalationClauseLogs");

            migrationBuilder.DropTable(
                name: "EscalationClauses");

            migrationBuilder.DropTable(
                name: "FavouriteDetailLogs");

            migrationBuilder.DropTable(
                name: "FavouriteDetails");

            migrationBuilder.DropTable(
                name: "FavouriteLogs");

            migrationBuilder.DropTable(
                name: "GuideDetailAttachmentLogs");

            migrationBuilder.DropTable(
                name: "GuideDetailAttachments");

            migrationBuilder.DropTable(
                name: "GuideDetailLogs");

            migrationBuilder.DropTable(
                name: "GuideLogs");

            migrationBuilder.DropTable(
                name: "HomeSearchPreferenceLogs");

            migrationBuilder.DropTable(
                name: "HomeSearchPreferences");

            migrationBuilder.DropTable(
                name: "MessageDetails");

            migrationBuilder.DropTable(
                name: "OfferContingencies");

            migrationBuilder.DropTable(
                name: "OfferContingencyLogs");

            migrationBuilder.DropTable(
                name: "OfferDetailLogs");

            migrationBuilder.DropTable(
                name: "OfferDocumentLog");

            migrationBuilder.DropTable(
                name: "OfferDocuments");

            migrationBuilder.DropTable(
                name: "OfferLogs");

            migrationBuilder.DropTable(
                name: "OfferPreparationStatuses");

            migrationBuilder.DropTable(
                name: "OfferPreparationStatusLog");

            migrationBuilder.DropTable(
                name: "PropertiesLogs");

            migrationBuilder.DropTable(
                name: "PropertyAddresses");

            migrationBuilder.DropTable(
                name: "PropertyAddressLogs");

            migrationBuilder.DropTable(
                name: "PropertyAttachments");

            migrationBuilder.DropTable(
                name: "PropertyDetailLogs");

            migrationBuilder.DropTable(
                name: "PropertyDetails");

            migrationBuilder.DropTable(
                name: "PropertyFeatureLogs");

            migrationBuilder.DropTable(
                name: "PropertyFeatures");

            migrationBuilder.DropTable(
                name: "PropertyLocationLogs");

            migrationBuilder.DropTable(
                name: "PropertyLocations");

            migrationBuilder.DropTable(
                name: "SmsValidation");

            migrationBuilder.DropTable(
                name: "TourRequestLogs");

            migrationBuilder.DropTable(
                name: "TourRequests");

            migrationBuilder.DropTable(
                name: "UserLogs");

            migrationBuilder.DropTable(
                name: "UserTokenLogs");

            migrationBuilder.DropTable(
                name: "Definitions");

            migrationBuilder.DropTable(
                name: "Favourites");

            migrationBuilder.DropTable(
                name: "GuideDetails");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Offers");

            migrationBuilder.DropTable(
                name: "Guides");

            migrationBuilder.DropTable(
                name: "Properties");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
