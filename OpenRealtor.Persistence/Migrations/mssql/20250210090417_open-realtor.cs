using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class openrealtor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Agents",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    Phone = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    OfficeName = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    MlsId = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agents", x => x.Id);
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
                name: "Guides",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guides", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    LastName = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Password = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "NVARCHAR(15)", nullable: false),
                    RoleTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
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
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Properties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Properties_Agents_AgentId",
                        column: x => x.AgentId,
                        principalTable: "Agents",
                        principalColumn: "Id");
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
                name: "Favourites",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UserId1 = table.Column<long>(type: "bigint", nullable: true),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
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
                name: "BuyerGroups",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    UserId1 = table.Column<long>(type: "bigint", nullable: true),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BuyerGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BuyerGroups_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BuyerGroups_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BuyerGroups_Users_UserId1",
                        column: x => x.UserId1,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    OfferAmount = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    InitialDeposit = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ClosingDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: true),
                    DownPaymentTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    DownPayment = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    UserId1 = table.Column<long>(type: "bigint", nullable: true),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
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
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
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
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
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
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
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
                name: "GuideDetailAttachments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideDetailId = table.Column<long>(type: "bigint", nullable: false),
                    FileName = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    FileUrl = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    FileType = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    FileSize = table.Column<string>(type: "BLOB", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false),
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
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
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
                name: "BuyerGroupMembers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuyerGroupId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    LastName = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BuyerGroupMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BuyerGroupMembers_BuyerGroups_BuyerGroupId",
                        column: x => x.BuyerGroupId,
                        principalTable: "BuyerGroups",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BuyerGroupMembers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OfferContingencies",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    ContingencyTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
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
                name: "OfferDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    LoanApplicationDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    LoanCommitmentDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    InspectionRevokeDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    DefectAllowanceDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    PestInspectionDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    PestInspectionRevokeDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    Note = table.Column<string>(type: "NVARCHAR(2000)", nullable: true),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferDetails_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Definitions",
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
                    { new Guid("ea8c3d59-2397-4866-b16b-20e3f2136b7a"), "Property status", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Property_Status_Key" },
                    { new Guid("fece1639-b07c-46df-a5ba-714322fc4905"), "Property listening status", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Property_Listening_Status_Key" }
                });

            migrationBuilder.InsertData(
                table: "DefinitionDetails",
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
                    { new Guid("4549a1da-a39a-41a2-b6a4-4d9bffc48b1e"), new Guid("fece1639-b07c-46df-a5ba-714322fc4905"), "inactive", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "IA", (short)0, "InActive" },
                    { new Guid("4bda18f9-bcd4-48b8-a77b-2e4fb01bc81a"), new Guid("0025fc87-231c-4a59-9396-512147e44cb8"), "Mortgage", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "M", (short)0, "Mortgage" },
                    { new Guid("4ff1cb90-69d8-464f-bf4b-c97ae4ccaad2"), new Guid("2e7597ab-7cfc-4492-b8b2-30256e239ac7"), "Active", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "A", (short)0, "Active" },
                    { new Guid("5efca0e5-6085-4916-a0ab-8985bbf6e107"), new Guid("2ac12014-e27c-4c17-abab-bfa0c6667026"), "Has Basement", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HasBasement", (short)0, "HasBasement" },
                    { new Guid("669d5182-3a9a-45e4-8f1b-b1214e4fb0ec"), new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "Accepted", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "Accepted", (short)0, "Accepted" },
                    { new Guid("677627a2-8520-4d68-9285-ed1c92281b17"), new Guid("1345d5d3-d357-4e8c-ab9e-d0109df13d8f"), "Apartment", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "2", (short)0, "Apartment" },
                    { new Guid("687d537f-5f84-421e-bec8-cd1877483c06"), new Guid("0025fc87-231c-4a59-9396-512147e44cb8"), "Radon", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "R", (short)0, "Radon" },
                    { new Guid("723d2464-b8aa-4a5a-b10f-dbe42d479326"), new Guid("2ac12014-e27c-4c17-abab-bfa0c6667026"), "Heating Type", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HeatingType", (short)0, "HeatingType" },
                    { new Guid("84c22c9e-2ada-4cbb-8c34-39ab01eabcd9"), new Guid("2e7597ab-7cfc-4492-b8b2-30256e239ac7"), "banned", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "B", (short)0, "banned" },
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

            migrationBuilder.CreateIndex(
                name: "IX_BuyerGroupMembers_BuyerGroupId",
                table: "BuyerGroupMembers",
                column: "BuyerGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_BuyerGroupMembers_UserId",
                table: "BuyerGroupMembers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BuyerGroups_PropertyId",
                table: "BuyerGroups",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_BuyerGroups_UserId",
                table: "BuyerGroups",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BuyerGroups_UserId1",
                table: "BuyerGroups",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_DefinitionDetails_DefinitionId",
                table: "DefinitionDetails",
                column: "DefinitionId");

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
                name: "IX_OfferContingencies_OfferId",
                table: "OfferContingencies",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferDetails_OfferId",
                table: "OfferDetails",
                column: "OfferId");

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
                name: "IX_TourRequests_PropertyId",
                table: "TourRequests",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_TourRequests_UserId",
                table: "TourRequests",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BuyerGroupMembers");

            migrationBuilder.DropTable(
                name: "DefinitionDetails");

            migrationBuilder.DropTable(
                name: "FavouriteDetails");

            migrationBuilder.DropTable(
                name: "GuideDetailAttachments");

            migrationBuilder.DropTable(
                name: "OfferContingencies");

            migrationBuilder.DropTable(
                name: "OfferDetails");

            migrationBuilder.DropTable(
                name: "OfferPreparationStatuses");

            migrationBuilder.DropTable(
                name: "PropertyAddresses");

            migrationBuilder.DropTable(
                name: "PropertyDetails");

            migrationBuilder.DropTable(
                name: "PropertyFeatures");

            migrationBuilder.DropTable(
                name: "PropertyLocations");

            migrationBuilder.DropTable(
                name: "TourRequests");

            migrationBuilder.DropTable(
                name: "BuyerGroups");

            migrationBuilder.DropTable(
                name: "Definitions");

            migrationBuilder.DropTable(
                name: "Favourites");

            migrationBuilder.DropTable(
                name: "GuideDetails");

            migrationBuilder.DropTable(
                name: "Offers");

            migrationBuilder.DropTable(
                name: "Guides");

            migrationBuilder.DropTable(
                name: "Properties");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Agents");
        }
    }
}
