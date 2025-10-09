using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class buyercommissionrate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BuyerCommissionRate",
                table: "Offers",
                type: "NVARCHAR(10)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuyerCommissionRate",
                table: "_LogOffers",
                type: "NVARCHAR(10)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BuyerCommissionRate",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "BuyerCommissionRate",
                table: "_LogOffers");
        }
    }
}
