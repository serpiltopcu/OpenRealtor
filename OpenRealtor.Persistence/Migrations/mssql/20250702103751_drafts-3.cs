using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class drafts3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OfferPreparationStatuses_Users_UserId",
                table: "OfferPreparationStatuses");

            migrationBuilder.DropIndex(
                name: "IX_OfferPreparationStatuses_UserId",
                table: "OfferPreparationStatuses");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "OfferPreparationStatuses",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_OfferPreparationStatuses_UserId",
                table: "OfferPreparationStatuses",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_OfferPreparationStatuses_Users_UserId",
                table: "OfferPreparationStatuses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OfferPreparationStatuses_Users_UserId",
                table: "OfferPreparationStatuses");

            migrationBuilder.DropIndex(
                name: "IX_OfferPreparationStatuses_UserId",
                table: "OfferPreparationStatuses");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "OfferPreparationStatuses",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OfferPreparationStatuses_UserId",
                table: "OfferPreparationStatuses",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OfferPreparationStatuses_Users_UserId",
                table: "OfferPreparationStatuses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
