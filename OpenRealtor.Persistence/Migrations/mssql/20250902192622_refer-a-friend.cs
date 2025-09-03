using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class referafriend : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReferAFriends",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YourName = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    YourEmail = table.Column<string>(type: "NVARCHAR(250)", nullable: true),
                    TheirName = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    TheirEmail = table.Column<string>(type: "NVARCHAR(250)", nullable: false),
                    StatusKey = table.Column<string>(type: "NVARCHAR(20)", nullable: true),
                    CreatedByUserId = table.Column<int>(type: "INT", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferAFriends", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReferAFriends");
        }
    }
}
