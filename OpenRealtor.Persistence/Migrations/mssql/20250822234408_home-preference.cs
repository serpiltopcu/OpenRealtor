using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class homepreference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_HomeSearchPreferences_OfferId",
                table: "ReferralSources");

            migrationBuilder.InsertData(
                table: "DefinitionDetails",
                columns: new[] { "Id", "DefinitionId", "Description", "DmlDate", "DmlType", "DmlUserId", "IsActive", "Key", "Order", "Value" },
                values: new object[] { new Guid("487391d9-be0a-4a19-ad0c-6ec4c8f83a26"), new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "Waiting for Co-buyer’s Signature", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "WCS", (short)0, "Waiting for Co-buyer’s Signature" });

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSources_HomeSearchPreferenceId",
                table: "ReferralSources",
                column: "HomeSearchPreferenceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReferralSources_HomeSearchPreferences_HomeSearchPreferenceId",
                table: "ReferralSources",
                column: "HomeSearchPreferenceId",
                principalTable: "HomeSearchPreferences",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReferralSources_HomeSearchPreferences_HomeSearchPreferenceId",
                table: "ReferralSources");

            migrationBuilder.DropIndex(
                name: "IX_ReferralSources_HomeSearchPreferenceId",
                table: "ReferralSources");

            migrationBuilder.DeleteData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("487391d9-be0a-4a19-ad0c-6ec4c8f83a26"));

            migrationBuilder.AddForeignKey(
                name: "FK_ReferralSources_HomeSearchPreferences_OfferId",
                table: "ReferralSources",
                column: "OfferId",
                principalTable: "HomeSearchPreferences",
                principalColumn: "Id");
        }
    }
}
