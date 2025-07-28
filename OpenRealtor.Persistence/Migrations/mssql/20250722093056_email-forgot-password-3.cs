using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class emailforgotpassword3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmailValidation_Users_UserId",
                table: "EmailValidation");

            migrationBuilder.DropIndex(
                name: "IX_EmailValidation_UserId",
                table: "EmailValidation");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "EmailValidation",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_EmailValidation_UserId",
                table: "EmailValidation",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_EmailValidation_Users_UserId",
                table: "EmailValidation",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmailValidation_Users_UserId",
                table: "EmailValidation");

            migrationBuilder.DropIndex(
                name: "IX_EmailValidation_UserId",
                table: "EmailValidation");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "EmailValidation",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmailValidation_UserId",
                table: "EmailValidation",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EmailValidation_Users_UserId",
                table: "EmailValidation",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
