using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class updateoffertable3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "OfferLogs");

            migrationBuilder.DropColumn(
                name: "DocumentTypeKey",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "File",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "DocumentTypeKey",
                table: "OfferDocumentLog");

            migrationBuilder.DropColumn(
                name: "File",
                table: "OfferDocumentLog");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "OfferDocumentLog");

            migrationBuilder.RenameColumn(
                name: "DownPaymentPercent",
                table: "Offers",
                newName: "DownPayment");

            migrationBuilder.RenameColumn(
                name: "DownPaymentPercent",
                table: "OfferLogs",
                newName: "DownPayment");

            migrationBuilder.RenameColumn(
                name: "ContentType",
                table: "OfferDocuments",
                newName: "TypeKey");

            migrationBuilder.RenameColumn(
                name: "ContentType",
                table: "OfferDocumentLog",
                newName: "TypeKey");

            migrationBuilder.AddColumn<long>(
                name: "DocumentId",
                table: "OfferDocuments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "OfferDocumentLog",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<long>(
                name: "DocumentId",
                table: "OfferDocumentLog",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "UserDocumentLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    File = table.Column<byte[]>(type: "VARBINARY(MAX)", nullable: false),
                    ContentType = table.Column<string>(type: "NVARCHAR(20)", nullable: false),
                    FileName = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    DocumentTypeKey = table.Column<string>(type: "NVARCHAR(20)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    LogType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDocumentLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    File = table.Column<byte[]>(type: "VARBINARY(MAX)", nullable: false),
                    ContentType = table.Column<string>(type: "NVARCHAR(20)", nullable: false),
                    FileName = table.Column<string>(type: "NVARCHAR(200)", nullable: false),
                    DocumentTypeKey = table.Column<string>(type: "NVARCHAR(20)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDocuments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OfferDocuments_DocumentId",
                table: "OfferDocuments",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDocuments_UserId",
                table: "UserDocuments",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_OfferDocuments_UserDocuments_DocumentId",
                table: "OfferDocuments",
                column: "DocumentId",
                principalTable: "UserDocuments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OfferDocuments_UserDocuments_DocumentId",
                table: "OfferDocuments");

            migrationBuilder.DropTable(
                name: "UserDocumentLogs");

            migrationBuilder.DropTable(
                name: "UserDocuments");

            migrationBuilder.DropIndex(
                name: "IX_OfferDocuments_DocumentId",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "DocumentId",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "DocumentId",
                table: "OfferDocumentLog");

            migrationBuilder.RenameColumn(
                name: "DownPayment",
                table: "Offers",
                newName: "DownPaymentPercent");

            migrationBuilder.RenameColumn(
                name: "DownPayment",
                table: "OfferLogs",
                newName: "DownPaymentPercent");

            migrationBuilder.RenameColumn(
                name: "TypeKey",
                table: "OfferDocuments",
                newName: "ContentType");

            migrationBuilder.RenameColumn(
                name: "TypeKey",
                table: "OfferDocumentLog",
                newName: "ContentType");

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "OfferLogs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "DocumentTypeKey",
                table: "OfferDocuments",
                type: "NVARCHAR(20)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "File",
                table: "OfferDocuments",
                type: "VARBINARY(MAX)",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "OfferDocuments",
                type: "NVARCHAR(200)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "OfferDocumentLog",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "DocumentTypeKey",
                table: "OfferDocumentLog",
                type: "NVARCHAR(20)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "File",
                table: "OfferDocumentLog",
                type: "VARBINARY(MAX)",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "OfferDocumentLog",
                type: "NVARCHAR(200)",
                nullable: false,
                defaultValue: "");
        }
    }
}
