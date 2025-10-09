using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.postgresql
{
    /// <inheritdoc />
    public partial class postgre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "_LogBuyers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BuyerId = table.Column<long>(type: "bigint", nullable: false),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    FirstName = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    LastName = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    Email = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    Address = table.Column<string>(type: "VARCHAR(300)", nullable: true),
                    SignatureBase64 = table.Column<string>(type: "TEXT", nullable: true),
                    SignatureDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LogBuyers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "_LogEscalationClauses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EscalationClauseId = table.Column<long>(type: "bigint", nullable: false),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    MaximumOfferPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    IncrementAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LogEscalationClauses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "_LogHomeSearchPreferences",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HomeSearchPreferenceId = table.Column<long>(type: "BIGINT", nullable: false),
                    MinPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    MaxPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    HomeTypeKeys = table.Column<string>(type: "VARCHAR(1000)", nullable: false),
                    BuyingTimeframeKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    WantToLiveInKeys = table.Column<string>(type: "VARCHAR(2000)", nullable: false),
                    BedroomCountKey = table.Column<string>(type: "VARCHAR(10)", nullable: false),
                    BathroomCountKey = table.Column<string>(type: "VARCHAR(10)", nullable: false),
                    MustToHaveKeys = table.Column<string>(type: "VARCHAR(2000)", nullable: false),
                    NewMustOptions = table.Column<string>(type: "VARCHAR(2000)", nullable: true),
                    NiceToHaveKeys = table.Column<string>(type: "VARCHAR(2000)", nullable: false),
                    NewNiceOptions = table.Column<string>(type: "VARCHAR(2000)", nullable: true),
                    Name = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    Email = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    Phone = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    IsProvidedRegister = table.Column<bool>(type: "boolean", nullable: false),
                    StatusKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LogHomeSearchPreferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "_LogOfferContingencyDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferContingencyDetailId = table.Column<long>(type: "bigint", nullable: false),
                    ParameterTypeKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    ParameterValue = table.Column<string>(type: "VARCHAR(500)", nullable: true),
                    StatusKey = table.Column<string>(type: "VARCHAR(20)", nullable: true),
                    ActionDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LogOfferContingencyDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "_LogOfferContingencys",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferContingencyId = table.Column<long>(type: "bigint", nullable: false),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    TypeKey = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    IsSelect = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LogOfferContingencys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "_LogOfferDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferDocumentId = table.Column<long>(type: "bigint", nullable: false),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    UserDocumentId = table.Column<long>(type: "bigint", nullable: false),
                    TypeKey = table.Column<string>(type: "VARCHAR(20)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LogOfferDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "_LogOffers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferId = table.Column<long>(type: "BIGINT", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: true),
                    PropertyAddress = table.Column<string>(type: "VARCHAR(300)", nullable: true),
                    PropertyUsingTypeKey = table.Column<string>(type: "VARCHAR(30)", nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    OfferValidityDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    OfferValidityTime = table.Column<string>(type: "VARCHAR(30)", nullable: true),
                    PayOptionTypeKey = table.Column<string>(type: "VARCHAR(30)", nullable: true),
                    DownPaymentTypeKey = table.Column<string>(type: "VARCHAR(30)", nullable: true),
                    DownPayment = table.Column<int>(type: "INTEGER", nullable: true),
                    InitialDeposit = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    AdditionalDeposit = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    PSSignDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    ClosingDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    ClosingTime = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    StatusKey = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    IsDraft = table.Column<bool>(type: "boolean", nullable: false),
                    CurrentStep = table.Column<int>(type: "integer", nullable: false),
                    StatusReason = table.Column<string>(type: "VARCHAR(2000)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LogOffers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "_LogUserDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserDocumentId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    File = table.Column<byte[]>(type: "BYTEA", nullable: false),
                    ContentType = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    FileName = table.Column<string>(type: "VARCHAR(200)", nullable: false),
                    DocumentTypeKey = table.Column<string>(type: "VARCHAR(20)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LogUserDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "_LogUsers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    LastName = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    Email = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    Password = table.Column<string>(type: "VARCHAR(250)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "VARCHAR(15)", nullable: true),
                    RoleTypeKey = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    Address = table.Column<string>(type: "VARCHAR(300)", nullable: true),
                    StatusKey = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    Provider = table.Column<string>(type: "VARCHAR(15)", nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsPhoneVerified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LogUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoBuyerLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CoBuyerLId = table.Column<long>(type: "bigint", nullable: false),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    FirstName = table.Column<string>(type: "text", nullable: true),
                    LastName = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    IsSameAddressWithBuyer = table.Column<bool>(type: "boolean", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: true),
                    SignatureBase64 = table.Column<string>(type: "text", nullable: true),
                    SignatureDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DmlType = table.Column<string>(type: "text", nullable: true),
                    LogDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoBuyerLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactRequests",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "VARCHAR(250)", nullable: false),
                    Email = table.Column<string>(type: "VARCHAR(250)", nullable: false),
                    Message = table.Column<string>(type: "VARCHAR(2000)", nullable: false),
                    StatusKey = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Definitions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Value = table.Column<string>(type: "VARCHAR(250)", nullable: false),
                    Description = table.Column<string>(type: "VARCHAR(250)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Definitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomeSearchPreferences",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MinPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    MaxPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    HomeTypeKeys = table.Column<string>(type: "VARCHAR(1000)", nullable: false),
                    BuyingTimeframeKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    WantToLiveInKeys = table.Column<string>(type: "VARCHAR(2000)", nullable: false),
                    BedroomCountKey = table.Column<string>(type: "VARCHAR(10)", nullable: false),
                    BathroomCountKey = table.Column<string>(type: "VARCHAR(10)", nullable: false),
                    MustToHaveKeys = table.Column<string>(type: "VARCHAR(2000)", nullable: false),
                    NewMustOptions = table.Column<string>(type: "VARCHAR(2000)", nullable: true),
                    NiceToHaveKeys = table.Column<string>(type: "VARCHAR(2000)", nullable: false),
                    NewNiceOptions = table.Column<string>(type: "VARCHAR(2000)", nullable: true),
                    Name = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    Email = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    Phone = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    IsProvidedRegister = table.Column<bool>(type: "boolean", nullable: false),
                    StatusKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeSearchPreferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReferAFriends",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    YourName = table.Column<string>(type: "VARCHAR(200)", nullable: false),
                    YourEmail = table.Column<string>(type: "VARCHAR(250)", nullable: true),
                    TheirName = table.Column<string>(type: "VARCHAR(200)", nullable: false),
                    TheirEmail = table.Column<string>(type: "VARCHAR(250)", nullable: false),
                    StatusKey = table.Column<string>(type: "VARCHAR(20)", nullable: true),
                    CreatedByUserId = table.Column<long>(type: "BIGINT", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferAFriends", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    LastName = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    Email = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    Password = table.Column<string>(type: "VARCHAR(250)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "VARCHAR(15)", nullable: true),
                    RoleTypeKey = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    Address = table.Column<string>(type: "VARCHAR(300)", nullable: true),
                    StatusKey = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    ProviderTypeKey = table.Column<string>(type: "VARCHAR(15)", nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsPhoneVerified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DefinitionDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DefinitionId = table.Column<long>(type: "BIGINT", nullable: false),
                    Key = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    Value = table.Column<string>(type: "VARCHAR(250)", nullable: false),
                    Description = table.Column<string>(type: "VARCHAR(250)", nullable: true),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I"),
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
                name: "EmailHistories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SenderEmail = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    UserId = table.Column<long>(type: "BIGINT", nullable: true),
                    RecipientEmail = table.Column<string>(type: "VARCHAR(250)", nullable: false),
                    Subject = table.Column<string>(type: "VARCHAR(500)", nullable: true),
                    Body = table.Column<string>(type: "TEXT", nullable: true),
                    StatusKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    ErrorMessage = table.Column<string>(type: "TEXT", nullable: true),
                    SentDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false),
                    AttachmentIds = table.Column<string>(type: "VARCHAR(300)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EmailValidation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "BIGINT", nullable: true),
                    Email = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    Code = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    IsUsed = table.Column<bool>(type: "boolean", nullable: false),
                    TypeKey = table.Column<string>(type: "VARCHAR(30)", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailValidation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailValidation_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Favourite",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "BIGINT", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DmlType = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favourite", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favourite_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeedBacks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "BIGINT", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "VARCHAR(2000)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedBacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedBacks_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OfferPreparationStatuses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "BIGINT", nullable: true),
                    HasPreApproval = table.Column<bool>(type: "boolean", nullable: false),
                    HasInitialDeposit = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferPreparationStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferPreparationStatuses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Properties",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    StatusKey = table.Column<string>(type: "text", nullable: true),
                    TypeKey = table.Column<string>(type: "text", nullable: true),
                    ListingStatusKey = table.Column<string>(type: "text", nullable: true),
                    ListingTypeKey = table.Column<string>(type: "text", nullable: true),
                    AgentId = table.Column<long>(type: "BIGINT", nullable: true),
                    MlsId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DmlType = table.Column<string>(type: "text", nullable: true)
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
                name: "UserDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "BIGINT", nullable: false),
                    File = table.Column<byte[]>(type: "BYTEA", nullable: false),
                    ContentType = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    FileName = table.Column<string>(type: "VARCHAR(200)", nullable: false),
                    DocumentTypeKey = table.Column<string>(type: "VARCHAR(20)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDocuments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTokenLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "BIGINT", nullable: false),
                    LoginDate = table.Column<DateTime>(type: "TIMESTAMP", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "TIMESTAMP", nullable: false),
                    DeviceId = table.Column<string>(type: "VARCHAR(150)", nullable: true),
                    TokenCode = table.Column<string>(type: "VARCHAR(150)", nullable: false),
                    Language = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    ClientIp = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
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
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    SenderId = table.Column<long>(type: "BIGINT", nullable: false),
                    ReceiverId = table.Column<long>(type: "BIGINT", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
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
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PropertyId = table.Column<long>(type: "bigint", nullable: true),
                    PropertyAddress = table.Column<string>(type: "VARCHAR(300)", nullable: true),
                    PropertyUsingTypeKey = table.Column<string>(type: "VARCHAR(30)", nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    OfferValidityDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    OfferValidityTime = table.Column<string>(type: "VARCHAR(30)", nullable: true),
                    PayOptionTypeKey = table.Column<string>(type: "VARCHAR(30)", nullable: true),
                    DownPaymentTypeKey = table.Column<string>(type: "VARCHAR(30)", nullable: true),
                    DownPayment = table.Column<int>(type: "INTEGER", nullable: true),
                    InitialDeposit = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    AdditionalDeposit = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    PSSignDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    ClosingDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    ClosingTime = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    StatusKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    IsDraft = table.Column<bool>(type: "boolean", nullable: false),
                    CurrentStep = table.Column<int>(type: "integer", nullable: false),
                    StatusReason = table.Column<string>(type: "VARCHAR(2000)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Offers_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MessageDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MessageId = table.Column<long>(type: "bigint", nullable: false),
                    FromUserId = table.Column<long>(type: "BIGINT", nullable: false),
                    ToUserId = table.Column<long>(type: "BIGINT", nullable: false),
                    Text = table.Column<string>(type: "VARCHAR(500)", nullable: false),
                    StatusKey = table.Column<string>(type: "VARCHAR(10)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP", nullable: true)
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
                name: "Buyers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferId = table.Column<long>(type: "BIGINT", nullable: false),
                    FirstName = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    LastName = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    Email = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    Address = table.Column<string>(type: "VARCHAR(300)", nullable: true),
                    SignatureBase64 = table.Column<string>(type: "TEXT", nullable: true),
                    SignatureDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buyers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Buyers_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CoBuyers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferId = table.Column<long>(type: "BIGINT", nullable: false),
                    FirstName = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    LastName = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    Email = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    IsSameAddressWithBuyer = table.Column<bool>(type: "boolean", nullable: false),
                    Address = table.Column<string>(type: "VARCHAR(300)", nullable: true),
                    SignatureBase64 = table.Column<string>(type: "TEXT", nullable: true),
                    SignatureDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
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
                });

            migrationBuilder.CreateTable(
                name: "EscalationClauses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferId = table.Column<long>(type: "BIGINT", nullable: false),
                    MaximumOfferPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    IncrementAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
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
                });

            migrationBuilder.CreateTable(
                name: "OfferContingencies",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferId = table.Column<long>(type: "BIGINT", nullable: false),
                    TypeKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    IsSelect = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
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
                });

            migrationBuilder.CreateTable(
                name: "OfferDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferId = table.Column<long>(type: "BIGINT", nullable: false),
                    UserDocumentId = table.Column<long>(type: "BIGINT", nullable: false),
                    TypeKey = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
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
                        name: "FK_OfferDocuments_UserDocuments_UserDocumentId",
                        column: x => x.UserDocumentId,
                        principalTable: "UserDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReferralSources",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferId = table.Column<long>(type: "BIGINT", nullable: true),
                    HomeSearchPreferenceId = table.Column<long>(type: "BIGINT", nullable: true),
                    SourceKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    OtherText = table.Column<string>(type: "VARCHAR(250)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferralSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferralSources_HomeSearchPreferences_HomeSearchPreferenceId",
                        column: x => x.HomeSearchPreferenceId,
                        principalTable: "HomeSearchPreferences",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReferralSources_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OfferContingencyDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "BIGINT", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferContingencyId = table.Column<long>(type: "BIGINT", nullable: false),
                    ParameterTypeKey = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    ActionDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: true),
                    ParameterValue = table.Column<string>(type: "VARCHAR(500)", nullable: true),
                    StatusKey = table.Column<string>(type: "VARCHAR(20)", nullable: true),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "TIMESTAMP(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    DmlType = table.Column<string>(type: "VARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferContingencyDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferContingencyDetails_OfferContingencies_OfferContingency~",
                        column: x => x.OfferContingencyId,
                        principalTable: "OfferContingencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Buyers_OfferId",
                table: "Buyers",
                column: "OfferId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CoBuyers_OfferId",
                table: "CoBuyers",
                column: "OfferId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DefinitionDetails_DefinitionId",
                table: "DefinitionDetails",
                column: "DefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailHistories_UserId",
                table: "EmailHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailValidation_UserId",
                table: "EmailValidation",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EscalationClauses_OfferId",
                table: "EscalationClauses",
                column: "OfferId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Favourite_UserId",
                table: "Favourite",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedBacks_UserId",
                table: "FeedBacks",
                column: "UserId");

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
                name: "IX_OfferContingencyDetails_OfferContingencyId",
                table: "OfferContingencyDetails",
                column: "OfferContingencyId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferDocuments_OfferId",
                table: "OfferDocuments",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferDocuments_UserDocumentId",
                table: "OfferDocuments",
                column: "UserDocumentId");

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
                name: "IX_Properties_AgentId",
                table: "Properties",
                column: "AgentId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_HomeSearchPreferenceId",
                table: "ReferralSources",
                column: "HomeSearchPreferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_OfferId",
                table: "ReferralSources",
                column: "OfferId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserDocuments_UserId",
                table: "UserDocuments",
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
                name: "_LogBuyers");

            migrationBuilder.DropTable(
                name: "_LogEscalationClauses");

            migrationBuilder.DropTable(
                name: "_LogHomeSearchPreferences");

            migrationBuilder.DropTable(
                name: "_LogOfferContingencyDetails");

            migrationBuilder.DropTable(
                name: "_LogOfferContingencys");

            migrationBuilder.DropTable(
                name: "_LogOfferDocuments");

            migrationBuilder.DropTable(
                name: "_LogOffers");

            migrationBuilder.DropTable(
                name: "_LogUserDocuments");

            migrationBuilder.DropTable(
                name: "_LogUsers");

            migrationBuilder.DropTable(
                name: "Buyers");

            migrationBuilder.DropTable(
                name: "CoBuyerLogs");

            migrationBuilder.DropTable(
                name: "CoBuyers");

            migrationBuilder.DropTable(
                name: "ContactRequests");

            migrationBuilder.DropTable(
                name: "DefinitionDetails");

            migrationBuilder.DropTable(
                name: "EmailHistories");

            migrationBuilder.DropTable(
                name: "EmailValidation");

            migrationBuilder.DropTable(
                name: "EscalationClauses");

            migrationBuilder.DropTable(
                name: "Favourite");

            migrationBuilder.DropTable(
                name: "FeedBacks");

            migrationBuilder.DropTable(
                name: "MessageDetails");

            migrationBuilder.DropTable(
                name: "OfferContingencyDetails");

            migrationBuilder.DropTable(
                name: "OfferDocuments");

            migrationBuilder.DropTable(
                name: "OfferPreparationStatuses");

            migrationBuilder.DropTable(
                name: "ReferAFriends");

            migrationBuilder.DropTable(
                name: "ReferralSources");

            migrationBuilder.DropTable(
                name: "UserTokenLogs");

            migrationBuilder.DropTable(
                name: "Definitions");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "OfferContingencies");

            migrationBuilder.DropTable(
                name: "UserDocuments");

            migrationBuilder.DropTable(
                name: "HomeSearchPreferences");

            migrationBuilder.DropTable(
                name: "Offers");

            migrationBuilder.DropTable(
                name: "Properties");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
