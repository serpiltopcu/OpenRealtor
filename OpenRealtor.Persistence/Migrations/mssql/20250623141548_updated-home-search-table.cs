using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class updatedhomesearchtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HomeTypeCombo",
                table: "HomeSearchPreferences");

            migrationBuilder.DropColumn(
                name: "HomeTypeMulti",
                table: "HomeSearchPreferences");

            migrationBuilder.RenameColumn(
                name: "PriceMin",
                table: "HomeSearchPreferences",
                newName: "MinPrice");

            migrationBuilder.RenameColumn(
                name: "PriceMax",
                table: "HomeSearchPreferences",
                newName: "MaxPrice");

            migrationBuilder.RenameColumn(
                name: "PreferredCities",
                table: "HomeSearchPreferences",
                newName: "WantToLiveInKeys");

            migrationBuilder.RenameColumn(
                name: "NiceToHaves",
                table: "HomeSearchPreferences",
                newName: "NiceToHaveKeys");

            migrationBuilder.RenameColumn(
                name: "MustHaves",
                table: "HomeSearchPreferences",
                newName: "NewNiceOptions");

            migrationBuilder.RenameColumn(
                name: "HomeTypeSingle",
                table: "HomeSearchPreferences",
                newName: "IsProvidedRegister");

            migrationBuilder.RenameColumn(
                name: "BuyingTimelineKey",
                table: "HomeSearchPreferences",
                newName: "BuyingTimeframeKey");

            migrationBuilder.RenameColumn(
                name: "BedroomCount",
                table: "HomeSearchPreferences",
                newName: "BedroomCountKey");

            migrationBuilder.AddColumn<string>(
                name: "BathroomCountKey",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HomeTypeKeys",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(1000)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MustToHaveKeys",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(2000)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NewMustOptions",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(2000)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(100)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReferralSourceOther",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(300)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BathroomCountKey",
                table: "HomeSearchPreferences");

            migrationBuilder.DropColumn(
                name: "HomeTypeKeys",
                table: "HomeSearchPreferences");

            migrationBuilder.DropColumn(
                name: "MustToHaveKeys",
                table: "HomeSearchPreferences");

            migrationBuilder.DropColumn(
                name: "NewMustOptions",
                table: "HomeSearchPreferences");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "HomeSearchPreferences");

            migrationBuilder.DropColumn(
                name: "ReferralSourceOther",
                table: "HomeSearchPreferences");

            migrationBuilder.RenameColumn(
                name: "WantToLiveInKeys",
                table: "HomeSearchPreferences",
                newName: "PreferredCities");

            migrationBuilder.RenameColumn(
                name: "NiceToHaveKeys",
                table: "HomeSearchPreferences",
                newName: "NiceToHaves");

            migrationBuilder.RenameColumn(
                name: "NewNiceOptions",
                table: "HomeSearchPreferences",
                newName: "MustHaves");

            migrationBuilder.RenameColumn(
                name: "MinPrice",
                table: "HomeSearchPreferences",
                newName: "PriceMin");

            migrationBuilder.RenameColumn(
                name: "MaxPrice",
                table: "HomeSearchPreferences",
                newName: "PriceMax");

            migrationBuilder.RenameColumn(
                name: "IsProvidedRegister",
                table: "HomeSearchPreferences",
                newName: "HomeTypeSingle");

            migrationBuilder.RenameColumn(
                name: "BuyingTimeframeKey",
                table: "HomeSearchPreferences",
                newName: "BuyingTimelineKey");

            migrationBuilder.RenameColumn(
                name: "BedroomCountKey",
                table: "HomeSearchPreferences",
                newName: "BedroomCount");

            migrationBuilder.AddColumn<bool>(
                name: "HomeTypeCombo",
                table: "HomeSearchPreferences",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HomeTypeMulti",
                table: "HomeSearchPreferences",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
