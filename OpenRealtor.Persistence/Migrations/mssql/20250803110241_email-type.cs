using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class emailtype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TypeKey",
                table: "EmailValidation",
                type: "NVARCHAR(30)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(10)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TypeKey",
                table: "EmailValidation",
                type: "NVARCHAR(10)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(30)");
        }
    }
}
