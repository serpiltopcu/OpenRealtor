using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class referrersource1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_HomeSearchPreferences_OfferId",
                table: "ReferralSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_Offers_OfferId",
                table: "ReferralSources");

            migrationBuilder.DropIndex(
                name: "IX_ReferralSources_OfferId",
                table: "ReferralSources");

            migrationBuilder.AlterColumn<long>(
                name: "OfferId",
                table: "ReferralSources",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_OfferId",
                table: "ReferralSources",
                column: "OfferId",
                unique: true,
                filter: "[OfferId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ReferralSources_HomeSearchPreferences_OfferId",
                table: "ReferralSources",
                column: "OfferId",
                principalTable: "HomeSearchPreferences",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReferralSources_Offers_OfferId",
                table: "ReferralSources",
                column: "OfferId",
                principalTable: "Offers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_HomeSearchPreferences_OfferId",
                table: "ReferralSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_Offers_OfferId",
                table: "ReferralSources");

            migrationBuilder.DropIndex(
                name: "IX_ReferralSources_OfferId",
                table: "ReferralSources");

            migrationBuilder.AlterColumn<long>(
                name: "OfferId",
                table: "ReferralSources",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_OfferId",
                table: "ReferralSources",
                column: "OfferId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReferralSources_HomeSearchPreferences_OfferId",
                table: "ReferralSources",
                column: "OfferId",
                principalTable: "HomeSearchPreferences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReferralSources_Offers_OfferId",
                table: "ReferralSources",
                column: "OfferId",
                principalTable: "Offers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
