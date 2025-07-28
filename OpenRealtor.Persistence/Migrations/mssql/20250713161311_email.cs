using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class email : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SmsValidation_UserId",
                table: "SmsValidation");

            migrationBuilder.CreateTable(
                name: "EmailValidation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Code = table.Column<string>(type: "NVARCHAR(100)", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailValidation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailValidation_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SmsValidation_UserId",
                table: "SmsValidation",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmailValidation_UserId",
                table: "EmailValidation",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailValidation");

            migrationBuilder.DropIndex(
                name: "IX_SmsValidation_UserId",
                table: "SmsValidation");

            migrationBuilder.CreateIndex(
                name: "IX_SmsValidation_UserId",
                table: "SmsValidation",
                column: "UserId");
        }
    }
}
