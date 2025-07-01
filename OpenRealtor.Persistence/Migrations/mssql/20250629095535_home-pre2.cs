using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class homepre2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_Offers_OfferId",
                table: "ReferralSources");

            migrationBuilder.DropIndex(
                name: "IX_ReferralSources_OfferId",
                table: "ReferralSources");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "UserLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "UserDocumentLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "TourRequestLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "PropertyLocationLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "PropertyFeatureLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "PropertyDetailLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "PropertyAddressLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "PropertiesLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "OfferPreparationStatusLog");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "OfferLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "OfferDocumentLog");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "OfferContingencyLogs");

            migrationBuilder.DropColumn(
                name: "ReferralSourceOther",
                table: "HomeSearchPreferences");

            migrationBuilder.DropColumn(
                name: "HomeTypeCombo",
                table: "HomeSearchPreferenceLogs");

            migrationBuilder.DropColumn(
                name: "HomeTypeMulti",
                table: "HomeSearchPreferenceLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "HomeSearchPreferenceLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "GuideLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "GuideDetailLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "GuideDetailAttachmentLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "FavouriteLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "FavouriteDetailLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "EscalationClauseLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "CoBuyerLogs");

            migrationBuilder.DropColumn(
                name: "LogType",
                table: "AgentLogs");

            migrationBuilder.RenameColumn(
                name: "ReferralSourceKey",
                table: "HomeSearchPreferences",
                newName: "StatusKey");

            migrationBuilder.RenameColumn(
                name: "ReferralSourceKey",
                table: "HomeSearchPreferenceLogs",
                newName: "StatusKey");

            migrationBuilder.RenameColumn(
                name: "PriceMin",
                table: "HomeSearchPreferenceLogs",
                newName: "MinPrice");

            migrationBuilder.RenameColumn(
                name: "PriceMax",
                table: "HomeSearchPreferenceLogs",
                newName: "MaxPrice");

            migrationBuilder.RenameColumn(
                name: "PreferredCities",
                table: "HomeSearchPreferenceLogs",
                newName: "WantToLiveInKeys");

            migrationBuilder.RenameColumn(
                name: "NiceToHaves",
                table: "HomeSearchPreferenceLogs",
                newName: "NiceToHaveKeys");

            migrationBuilder.RenameColumn(
                name: "MustHaves",
                table: "HomeSearchPreferenceLogs",
                newName: "MustToHaveKeys");

            migrationBuilder.RenameColumn(
                name: "HomeTypeSingle",
                table: "HomeSearchPreferenceLogs",
                newName: "IsProvidedRegister");

            migrationBuilder.RenameColumn(
                name: "BuyingTimelineKey",
                table: "HomeSearchPreferenceLogs",
                newName: "BuyingTimeframeKey");

            migrationBuilder.RenameColumn(
                name: "BedroomCount",
                table: "HomeSearchPreferenceLogs",
                newName: "BedroomCountKey");

            migrationBuilder.AlterColumn<long>(
                name: "OfferId",
                table: "ReferralSources",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "HomeSearchPreferenceId",
                table: "ReferralSources",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "BathroomCountKey",
                table: "HomeSearchPreferenceLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HomeTypeKeys",
                table: "HomeSearchPreferenceLogs",
                type: "NVARCHAR(1000)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NewMustOptions",
                table: "HomeSearchPreferenceLogs",
                type: "NVARCHAR(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewNiceOptions",
                table: "HomeSearchPreferenceLogs",
                type: "NVARCHAR(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "HomeSearchPreferenceLogs",
                type: "NVARCHAR(100)",
                nullable: false,
                defaultValue: "");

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

            migrationBuilder.DropColumn(
                name: "HomeSearchPreferenceId",
                table: "ReferralSources");

            migrationBuilder.DropColumn(
                name: "BathroomCountKey",
                table: "HomeSearchPreferenceLogs");

            migrationBuilder.DropColumn(
                name: "HomeTypeKeys",
                table: "HomeSearchPreferenceLogs");

            migrationBuilder.DropColumn(
                name: "NewMustOptions",
                table: "HomeSearchPreferenceLogs");

            migrationBuilder.DropColumn(
                name: "NewNiceOptions",
                table: "HomeSearchPreferenceLogs");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "HomeSearchPreferenceLogs");

            migrationBuilder.RenameColumn(
                name: "StatusKey",
                table: "HomeSearchPreferences",
                newName: "ReferralSourceKey");

            migrationBuilder.RenameColumn(
                name: "WantToLiveInKeys",
                table: "HomeSearchPreferenceLogs",
                newName: "PreferredCities");

            migrationBuilder.RenameColumn(
                name: "StatusKey",
                table: "HomeSearchPreferenceLogs",
                newName: "ReferralSourceKey");

            migrationBuilder.RenameColumn(
                name: "NiceToHaveKeys",
                table: "HomeSearchPreferenceLogs",
                newName: "NiceToHaves");

            migrationBuilder.RenameColumn(
                name: "MustToHaveKeys",
                table: "HomeSearchPreferenceLogs",
                newName: "MustHaves");

            migrationBuilder.RenameColumn(
                name: "MinPrice",
                table: "HomeSearchPreferenceLogs",
                newName: "PriceMin");

            migrationBuilder.RenameColumn(
                name: "MaxPrice",
                table: "HomeSearchPreferenceLogs",
                newName: "PriceMax");

            migrationBuilder.RenameColumn(
                name: "IsProvidedRegister",
                table: "HomeSearchPreferenceLogs",
                newName: "HomeTypeSingle");

            migrationBuilder.RenameColumn(
                name: "BuyingTimeframeKey",
                table: "HomeSearchPreferenceLogs",
                newName: "BuyingTimelineKey");

            migrationBuilder.RenameColumn(
                name: "BedroomCountKey",
                table: "HomeSearchPreferenceLogs",
                newName: "BedroomCount");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "UserLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "UserDocumentLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "TourRequestLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AlterColumn<long>(
                name: "OfferId",
                table: "ReferralSources",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "PropertyLocationLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "PropertyFeatureLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "PropertyDetailLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "PropertyAddressLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "PropertiesLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "OfferPreparationStatusLog",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "OfferLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "OfferDocumentLog",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "OfferContingencyLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "ReferralSourceOther",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(300)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "HomeTypeCombo",
                table: "HomeSearchPreferenceLogs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HomeTypeMulti",
                table: "HomeSearchPreferenceLogs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "HomeSearchPreferenceLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "GuideLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "GuideDetailLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "GuideDetailAttachmentLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "FavouriteLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "FavouriteDetailLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "EscalationClauseLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "CoBuyerLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<string>(
                name: "LogType",
                table: "AgentLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_OfferId",
                table: "ReferralSources",
                column: "OfferId");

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
