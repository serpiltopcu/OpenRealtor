using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class updateoffertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Offers_Properties_PropertyId",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "DownPayment",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "UseLoan",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "WillBuyWithSomeoneElse",
                table: "Offers");

            migrationBuilder.RenameColumn(
                name: "PropertyUsingType",
                table: "Offers",
                newName: "PropertyUsingTypeKey");

            migrationBuilder.AlterColumn<long>(
                name: "PropertyId",
                table: "Offers",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "ClosingTime",
                table: "Offers",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DownPaymentPercent",
                table: "Offers",
                type: "INT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OfferValidityTime",
                table: "Offers",
                type: "NVARCHAR(30)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PayOptionTypeKey",
                table: "Offers",
                type: "NVARCHAR(30)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ToDate",
                table: "OfferContingencies",
                type: "DATETIME2(0)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDefectAllowance",
                table: "OfferContingencies",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FromDate",
                table: "OfferContingencies",
                type: "DATETIME2(0)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)");

            migrationBuilder.AlterColumn<decimal>(
                name: "DefectAllowance",
                table: "OfferContingencies",
                type: "DECIMAL(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "OfferContingencies",
                type: "NVARCHAR(300)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(300)");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "CoBuyers",
                type: "NVARCHAR(300)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(300)");

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_Properties_PropertyId",
                table: "Offers",
                column: "PropertyId",
                principalTable: "Properties",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Offers_Properties_PropertyId",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "ClosingTime",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "DownPaymentPercent",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "OfferValidityTime",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "PayOptionTypeKey",
                table: "Offers");

            migrationBuilder.RenameColumn(
                name: "PropertyUsingTypeKey",
                table: "Offers",
                newName: "PropertyUsingType");

            migrationBuilder.AlterColumn<long>(
                name: "PropertyId",
                table: "Offers",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DownPayment",
                table: "Offers",
                type: "INT",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "Offers",
                type: "DATETIME2(0)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "UseLoan",
                table: "Offers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "WillBuyWithSomeoneElse",
                table: "Offers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ToDate",
                table: "OfferContingencies",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDefectAllowance",
                table: "OfferContingencies",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FromDate",
                table: "OfferContingencies",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "DefectAllowance",
                table: "OfferContingencies",
                type: "DECIMAL(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "OfferContingencies",
                type: "NVARCHAR(300)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR(300)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "CoBuyers",
                type: "NVARCHAR(300)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR(300)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_Properties_PropertyId",
                table: "Offers",
                column: "PropertyId",
                principalTable: "Properties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
