using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class removetables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Favourites_Users_UserId",
                table: "Favourites");

            migrationBuilder.DropTable(
                name: "AgentLogs");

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
                name: "TourRequestLogs");

            migrationBuilder.DropTable(
                name: "TourRequests");

            migrationBuilder.DropTable(
                name: "GuideDetails");

            migrationBuilder.DropTable(
                name: "Guides");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Favourites",
                table: "Favourites");

            migrationBuilder.RenameTable(
                name: "Favourites",
                newName: "Favourite");

            migrationBuilder.RenameIndex(
                name: "IX_Favourites_UserId",
                table: "Favourite",
                newName: "IX_Favourite_UserId");

            migrationBuilder.AlterColumn<string>(
                name: "TypeKey",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(200)");

            migrationBuilder.AlterColumn<string>(
                name: "StatusKey",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Properties",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(10,2)");

            migrationBuilder.AlterColumn<string>(
                name: "MlsId",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<string>(
                name: "ListingTypeKey",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<string>(
                name: "ListingStatusKey",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<string>(
                name: "DmlType",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(10)",
                oldDefaultValue: "I");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DmlDate",
                table: "Properties",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(MAX)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Properties",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "StatusKey",
                table: "OfferContingencyLogs",
                type: "NVARCHAR(20)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusKey",
                table: "OfferContingencies",
                type: "NVARCHAR(20)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Favourite",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(250)");

            migrationBuilder.AlterColumn<string>(
                name: "DmlType",
                table: "Favourite",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(10)",
                oldDefaultValue: "I");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DmlDate",
                table: "Favourite",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Favourite",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Favourite",
                table: "Favourite",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Favourite_Users_UserId",
                table: "Favourite",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Favourite_Users_UserId",
                table: "Favourite");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Favourite",
                table: "Favourite");

            migrationBuilder.DropColumn(
                name: "StatusKey",
                table: "OfferContingencyLogs");

            migrationBuilder.DropColumn(
                name: "StatusKey",
                table: "OfferContingencies");

            migrationBuilder.RenameTable(
                name: "Favourite",
                newName: "Favourites");

            migrationBuilder.RenameIndex(
                name: "IX_Favourite_UserId",
                table: "Favourites",
                newName: "IX_Favourites_UserId");

            migrationBuilder.AlterColumn<string>(
                name: "TypeKey",
                table: "Properties",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Properties",
                type: "NVARCHAR(200)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StatusKey",
                table: "Properties",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Properties",
                type: "DECIMAL(10,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "MlsId",
                table: "Properties",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ListingTypeKey",
                table: "Properties",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ListingStatusKey",
                table: "Properties",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DmlType",
                table: "Properties",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DmlDate",
                table: "Properties",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Properties",
                type: "NVARCHAR(MAX)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Properties",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Favourites",
                type: "NVARCHAR(250)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DmlType",
                table: "Favourites",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DmlDate",
                table: "Favourites",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Favourites",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Favourites",
                table: "Favourites",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AgentLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    Email = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    MlsId = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    OfficeName = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    Phone = table.Column<string>(type: "NVARCHAR(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgentLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FavouriteDetailLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    FavouriteId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavouriteDetailLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FavouriteDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FavouriteId = table.Column<long>(type: "bigint", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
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
                name: "FavouriteLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    Title = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false)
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
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DmlType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileSize = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuideDetailId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false)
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
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DmlType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    GuideId = table.Column<long>(type: "bigint", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DmlType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                    Description = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guides", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertiesLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgentId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    Description = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ListingStatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ListingTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    Price = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    TypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertiesLogs", x => x.Id);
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
                    Country = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    State = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ZipCode = table.Column<string>(type: "NVARCHAR(20)", nullable: false)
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
                name: "PropertyAddressLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    City = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Country = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    State = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ZipCode = table.Column<string>(type: "NVARCHAR(20)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAddressLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyAttachments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Url = table.Column<string>(type: "NVARCHAR(2000)", nullable: false)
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
                name: "PropertyDetailLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LotSize = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    SquareSize = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    TotalBedrooms = table.Column<short>(type: "smallint", nullable: false),
                    TotalFullBathrooms = table.Column<short>(type: "smallint", nullable: false),
                    TotalHalfBathrooms = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyDetailLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LotSize = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    SquareSize = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    TotalBedrooms = table.Column<short>(type: "smallint", nullable: false),
                    TotalFullBathrooms = table.Column<short>(type: "smallint", nullable: false),
                    TotalHalfBathrooms = table.Column<short>(type: "smallint", nullable: false)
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
                name: "PropertyFeatureLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    ParameterKey = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ParameterValue = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyFeatureLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyFeatures",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ParameterKey = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    ParameterValue = table.Column<string>(type: "NVARCHAR(250)", nullable: false)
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
                name: "PropertyLocationLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    City = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Country = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Lat = table.Column<decimal>(type: "DECIMAL(10,7)", nullable: false),
                    Lng = table.Column<decimal>(type: "DECIMAL(10,7)", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyLocationLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyLocations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    City = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    Country = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Lat = table.Column<decimal>(type: "DECIMAL(10,7)", nullable: false),
                    Lng = table.Column<decimal>(type: "DECIMAL(10,7)", nullable: false)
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
                name: "TourRequestLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    Note = table.Column<string>(type: "NVARCHAR(2000)", nullable: true),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourRequestLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TourRequests",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "NVARCHAR(2000)", nullable: true),
                    RequestDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false)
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
                name: "GuideDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideId = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    Icon = table.Column<string>(type: "NVARCHAR(100)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR(100)", nullable: false)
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
                name: "GuideDetailAttachments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideDetailId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    FileName = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    FileSize = table.Column<byte[]>(type: "VARBINARY(MAX)", nullable: false),
                    FileType = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    FileUrl = table.Column<string>(type: "NVARCHAR(500)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Order = table.Column<short>(type: "smallint", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_FavouriteDetails_FavouriteId",
                table: "FavouriteDetails",
                column: "FavouriteId");

            migrationBuilder.CreateIndex(
                name: "IX_FavouriteDetails_PropertyId",
                table: "FavouriteDetails",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_GuideDetailAttachments_GuideDetailId",
                table: "GuideDetailAttachments",
                column: "GuideDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_GuideDetails_GuideId",
                table: "GuideDetails",
                column: "GuideId");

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
                name: "IX_TourRequests_PropertyId",
                table: "TourRequests",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_TourRequests_UserId",
                table: "TourRequests",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Favourites_Users_UserId",
                table: "Favourites",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
