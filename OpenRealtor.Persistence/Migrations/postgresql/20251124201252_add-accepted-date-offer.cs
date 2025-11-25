using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.postgresql
{
    /// <inheritdoc />
    public partial class addaccepteddateoffer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AcceptedDate",
                table: "Offers",
                type: "TIMESTAMP without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AcceptedDate",
                table: "_LogOffers",
                type: "TIMESTAMP without time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcceptedDate",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "AcceptedDate",
                table: "_LogOffers");
        }
    }
}
