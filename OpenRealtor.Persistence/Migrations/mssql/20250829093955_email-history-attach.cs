using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class emailhistoryattach : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttachmentUrls",
                table: "EmailHistories");

            migrationBuilder.AddColumn<string>(
                name: "AttachmentIds",
                table: "EmailHistories",
                type: "NVARCHAR(300)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttachmentIds",
                table: "EmailHistories");

            migrationBuilder.AddColumn<string>(
                name: "AttachmentUrls",
                table: "EmailHistories",
                type: "NVARCHAR(MAX)",
                nullable: true);
        }
    }
}
