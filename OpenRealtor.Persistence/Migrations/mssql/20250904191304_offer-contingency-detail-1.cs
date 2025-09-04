using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class offercontingencydetail1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ActionDate",
                table: "OfferContingencyDetails",
                type: "DATETIME2(0)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "OfferContingencyDetails",
                type: "INT",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActionDate",
                table: "_LogOfferContingencyDetails",
                type: "DATETIME2(0)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActionDate",
                table: "OfferContingencyDetails");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "OfferContingencyDetails");

            migrationBuilder.DropColumn(
                name: "ActionDate",
                table: "_LogOfferContingencyDetails");
        }
    }
}
