using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class updatedhomesearchtable2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "NewNiceOptions",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(2000)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(2000)");

            migrationBuilder.AlterColumn<string>(
                name: "NewMustOptions",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(2000)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(2000)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "NewNiceOptions",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(2000)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR(2000)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NewMustOptions",
                table: "HomeSearchPreferences",
                type: "NVARCHAR(2000)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR(2000)",
                oldNullable: true);
        }
    }
}
