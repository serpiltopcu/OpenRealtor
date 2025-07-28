using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class updateindex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buyers_Offers_OfferId1",
                table: "Buyers");

            migrationBuilder.DropForeignKey(
                name: "FK_CoBuyers_Offers_OfferId1",
                table: "CoBuyers");

            migrationBuilder.DropForeignKey(
                name: "FK_EscalationClauses_Offers_OfferId1",
                table: "EscalationClauses");

            migrationBuilder.DropForeignKey(
                name: "FK_Favourites_Users_UserId1",
                table: "Favourites");

            migrationBuilder.DropForeignKey(
                name: "FK_OfferContingencies_Offers_OfferId1",
                table: "OfferContingencies");

            migrationBuilder.DropForeignKey(
                name: "FK_OfferDocuments_Offers_OfferId1",
                table: "OfferDocuments");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_HomeSearchPreferences_OfferId",
                table: "ReferralSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_Offers_OfferId",
                table: "ReferralSources");

            migrationBuilder.DropIndex(
                name: "IX_ReferralSources_OfferId",
                table: "ReferralSources");

            migrationBuilder.DropIndex(
                name: "IX_OfferDocuments_OfferId1",
                table: "OfferDocuments");

            migrationBuilder.DropIndex(
                name: "IX_OfferContingencies_OfferId1",
                table: "OfferContingencies");

            migrationBuilder.DropIndex(
                name: "IX_Favourites_UserId1",
                table: "Favourites");

            migrationBuilder.DropIndex(
                name: "IX_EscalationClauses_OfferId",
                table: "EscalationClauses");

            migrationBuilder.DropIndex(
                name: "IX_EscalationClauses_OfferId1",
                table: "EscalationClauses");

            migrationBuilder.DropIndex(
                name: "IX_CoBuyers_OfferId",
                table: "CoBuyers");

            migrationBuilder.DropIndex(
                name: "IX_CoBuyers_OfferId1",
                table: "CoBuyers");

            migrationBuilder.DropIndex(
                name: "IX_Buyers_OfferId",
                table: "Buyers");

            migrationBuilder.DropIndex(
                name: "IX_Buyers_OfferId1",
                table: "Buyers");

            migrationBuilder.DropColumn(
                name: "OfferId1",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "OfferId1",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "Favourites");

            migrationBuilder.DropColumn(
                name: "OfferId1",
                table: "EscalationClauses");

            migrationBuilder.DropColumn(
                name: "OfferId1",
                table: "CoBuyers");

            migrationBuilder.DropColumn(
                name: "OfferId1",
                table: "Buyers");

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

            migrationBuilder.CreateIndex(
                name: "IX_EscalationClauses_OfferId",
                table: "EscalationClauses",
                column: "OfferId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CoBuyers_OfferId",
                table: "CoBuyers",
                column: "OfferId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Buyers_OfferId",
                table: "Buyers",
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

            migrationBuilder.DropIndex(
                name: "IX_EscalationClauses_OfferId",
                table: "EscalationClauses");

            migrationBuilder.DropIndex(
                name: "IX_CoBuyers_OfferId",
                table: "CoBuyers");

            migrationBuilder.DropIndex(
                name: "IX_Buyers_OfferId",
                table: "Buyers");

            migrationBuilder.AlterColumn<long>(
                name: "OfferId",
                table: "ReferralSources",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "OfferId1",
                table: "OfferDocuments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OfferId1",
                table: "OfferContingencies",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserId1",
                table: "Favourites",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OfferId1",
                table: "EscalationClauses",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OfferId1",
                table: "CoBuyers",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OfferId1",
                table: "Buyers",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_OfferId",
                table: "ReferralSources",
                column: "OfferId",
                unique: true,
                filter: "[OfferId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OfferDocuments_OfferId1",
                table: "OfferDocuments",
                column: "OfferId1");

            migrationBuilder.CreateIndex(
                name: "IX_OfferContingencies_OfferId1",
                table: "OfferContingencies",
                column: "OfferId1");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId1",
                table: "Favourites",
                column: "UserId1");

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
                name: "IX_Buyers_OfferId",
                table: "Buyers",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_Buyers_OfferId1",
                table: "Buyers",
                column: "OfferId1",
                unique: true,
                filter: "[OfferId1] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Buyers_Offers_OfferId1",
                table: "Buyers",
                column: "OfferId1",
                principalTable: "Offers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CoBuyers_Offers_OfferId1",
                table: "CoBuyers",
                column: "OfferId1",
                principalTable: "Offers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EscalationClauses_Offers_OfferId1",
                table: "EscalationClauses",
                column: "OfferId1",
                principalTable: "Offers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Favourites_Users_UserId1",
                table: "Favourites",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OfferContingencies_Offers_OfferId1",
                table: "OfferContingencies",
                column: "OfferId1",
                principalTable: "Offers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OfferDocuments_Offers_OfferId1",
                table: "OfferDocuments",
                column: "OfferId1",
                principalTable: "Offers",
                principalColumn: "Id");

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
    }
}
