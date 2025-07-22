using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class emailforgotpassword2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmailValidation_EmailHistories_EmailId",
                table: "EmailValidation");

            migrationBuilder.DropIndex(
                name: "IX_EmailValidation_EmailId",
                table: "EmailValidation");

            migrationBuilder.DropColumn(
                name: "EmailId",
                table: "EmailValidation");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "EmailValidation",
                type: "NVARCHAR(100)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "EmailValidation");

            migrationBuilder.AddColumn<long>(
                name: "EmailId",
                table: "EmailValidation",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_EmailValidation_EmailId",
                table: "EmailValidation",
                column: "EmailId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EmailValidation_EmailHistories_EmailId",
                table: "EmailValidation",
                column: "EmailId",
                principalTable: "EmailHistories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
