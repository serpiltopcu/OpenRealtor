using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.postgresql
{
    /// <inheritdoc />
    public partial class datetimetimestamp1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "PSSignDate",
                table: "Offers",
                type: "DATE",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(0) without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "OfferValidityDate",
                table: "Offers",
                type: "DATE",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(0) without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "ClosingDate",
                table: "Offers",
                type: "DATE",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(0) without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ActionDate",
                table: "OfferContingencyDetails",
                type: "TIMESTAMP(0) without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(0) without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ExpireDate",
                table: "EmailValidation",
                type: "TIMESTAMP(0) without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(0) without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SentDate",
                table: "EmailHistories",
                type: "TIMESTAMP(0) without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(0) without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SignatureDate",
                table: "CoBuyers",
                type: "TIMESTAMP(0) without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(0) without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "SignatureDate",
                table: "Buyers",
                type: "TIMESTAMP(0) without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(0) without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "PSSignDate",
                table: "_LogOffers",
                type: "DATE",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "OfferValidityDate",
                table: "_LogOffers",
                type: "DATE",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "ClosingDate",
                table: "_LogOffers",
                type: "DATE",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP without time zone",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "PSSignDate",
                table: "Offers",
                type: "timestamp(0) without time zone",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "DATE",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "OfferValidityDate",
                table: "Offers",
                type: "timestamp(0) without time zone",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "DATE",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ClosingDate",
                table: "Offers",
                type: "timestamp(0) without time zone",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "DATE",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ActionDate",
                table: "OfferContingencyDetails",
                type: "timestamp(0) without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(0) without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ExpireDate",
                table: "EmailValidation",
                type: "timestamp(0) without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(0) without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SentDate",
                table: "EmailHistories",
                type: "timestamp(0) without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(0) without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SignatureDate",
                table: "CoBuyers",
                type: "timestamp(0) without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(0) without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "SignatureDate",
                table: "Buyers",
                type: "timestamp(0) without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(0) without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "PSSignDate",
                table: "_LogOffers",
                type: "TIMESTAMP without time zone",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "DATE",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "OfferValidityDate",
                table: "_LogOffers",
                type: "TIMESTAMP without time zone",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "DATE",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ClosingDate",
                table: "_LogOffers",
                type: "TIMESTAMP without time zone",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "DATE",
                oldNullable: true);
        }
    }
}
