using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class lograblefix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OfferDocuments_UserDocuments_DocumentId",
                table: "OfferDocuments");

            migrationBuilder.RenameColumn(
                name: "DocumentId",
                table: "OfferDocuments",
                newName: "UserDocumentId");

            migrationBuilder.RenameIndex(
                name: "IX_OfferDocuments_DocumentId",
                table: "OfferDocuments",
                newName: "IX_OfferDocuments_UserDocumentId");

            migrationBuilder.RenameColumn(
                name: "DocumentId",
                table: "OfferDocumentLog",
                newName: "UserDocumentId");

            migrationBuilder.AlterColumn<string>(
                name: "StatusKey",
                table: "OfferLogs",
                type: "NVARCHAR(50)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<string>(
                name: "TypeKey",
                table: "OfferDocumentLog",
                type: "NVARCHAR(20)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(20)");

            migrationBuilder.AddColumn<long>(
                name: "OfferDocumentId",
                table: "OfferDocumentLog",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<string>(
                name: "TypeKey",
                table: "OfferContingencyLogs",
                type: "NVARCHAR(50)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ToDate",
                table: "OfferContingencyLogs",
                type: "DATETIME2(0)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FromDate",
                table: "OfferContingencyLogs",
                type: "DATETIME2(0)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)");

            migrationBuilder.AlterColumn<decimal>(
                name: "DefectAllowance",
                table: "OfferContingencyLogs",
                type: "DECIMAL(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "OfferContingencyLogs",
                type: "NVARCHAR(300)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(300)");

            migrationBuilder.AddColumn<long>(
                name: "OfferContingencyId",
                table: "OfferContingencyLogs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<decimal>(
                name: "MaximumOfferPrice",
                table: "EscalationClauseLogs",
                type: "DECIMAL(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "IncrementAmount",
                table: "EscalationClauseLogs",
                type: "DECIMAL(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AddColumn<long>(
                name: "EscalationClauseId",
                table: "EscalationClauseLogs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "SignatureBase64",
                table: "CoBuyers",
                type: "NVARCHAR(MAX)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SignatureDate",
                table: "CoBuyers",
                type: "DATETIME2(0)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "SignatureDate",
                table: "CoBuyerLogs",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SignatureBase64",
                table: "CoBuyerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(MAX)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "CoBuyerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "LogDate",
                table: "CoBuyerLogs",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "CoBuyerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "CoBuyerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "CoBuyerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)");

            migrationBuilder.AlterColumn<string>(
                name: "DmlType",
                table: "CoBuyerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(10)",
                oldDefaultValue: "I");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DmlDate",
                table: "CoBuyerLogs",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "CoBuyerLogs",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "CoBuyerLogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(300)",
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CoBuyerLId",
                table: "CoBuyerLogs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsSameAddressWithBuyer",
                table: "CoBuyerLogs",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BuyerLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuyerId = table.Column<long>(type: "bigint", nullable: false),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    FirstName = table.Column<string>(type: "NVARCHAR(50)", nullable: true),
                    LastName = table.Column<string>(type: "NVARCHAR(50)", nullable: true),
                    Email = table.Column<string>(type: "NVARCHAR(50)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "NVARCHAR(50)", nullable: true),
                    Address = table.Column<string>(type: "NVARCHAR(300)", nullable: true),
                    SignatureBase64 = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    SignatureDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I"),
                    LogDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BuyerLogs", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_OfferDocuments_UserDocuments_UserDocumentId",
                table: "OfferDocuments",
                column: "UserDocumentId",
                principalTable: "UserDocuments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OfferDocuments_UserDocuments_UserDocumentId",
                table: "OfferDocuments");

            migrationBuilder.DropTable(
                name: "BuyerLogs");

            migrationBuilder.DropColumn(
                name: "OfferDocumentId",
                table: "OfferDocumentLog");

            migrationBuilder.DropColumn(
                name: "OfferContingencyId",
                table: "OfferContingencyLogs");

            migrationBuilder.DropColumn(
                name: "EscalationClauseId",
                table: "EscalationClauseLogs");

            migrationBuilder.DropColumn(
                name: "SignatureBase64",
                table: "CoBuyers");

            migrationBuilder.DropColumn(
                name: "SignatureDate",
                table: "CoBuyers");

            migrationBuilder.DropColumn(
                name: "CoBuyerLId",
                table: "CoBuyerLogs");

            migrationBuilder.DropColumn(
                name: "IsSameAddressWithBuyer",
                table: "CoBuyerLogs");

            migrationBuilder.RenameColumn(
                name: "UserDocumentId",
                table: "OfferDocuments",
                newName: "DocumentId");

            migrationBuilder.RenameIndex(
                name: "IX_OfferDocuments_UserDocumentId",
                table: "OfferDocuments",
                newName: "IX_OfferDocuments_DocumentId");

            migrationBuilder.RenameColumn(
                name: "UserDocumentId",
                table: "OfferDocumentLog",
                newName: "DocumentId");

            migrationBuilder.AlterColumn<string>(
                name: "StatusKey",
                table: "OfferLogs",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TypeKey",
                table: "OfferDocumentLog",
                type: "NVARCHAR(20)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR(20)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TypeKey",
                table: "OfferContingencyLogs",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR(50)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ToDate",
                table: "OfferContingencyLogs",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FromDate",
                table: "OfferContingencyLogs",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "DefectAllowance",
                table: "OfferContingencyLogs",
                type: "DECIMAL(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "OfferContingencyLogs",
                type: "NVARCHAR(300)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR(300)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "MaximumOfferPrice",
                table: "EscalationClauseLogs",
                type: "DECIMAL(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "IncrementAmount",
                table: "EscalationClauseLogs",
                type: "DECIMAL(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "SignatureDate",
                table: "CoBuyerLogs",
                type: "DATETIME2(0)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SignatureBase64",
                table: "CoBuyerLogs",
                type: "NVARCHAR(MAX)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "CoBuyerLogs",
                type: "NVARCHAR(50)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "LogDate",
                table: "CoBuyerLogs",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "CoBuyerLogs",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "CoBuyerLogs",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "CoBuyerLogs",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DmlType",
                table: "CoBuyerLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DmlDate",
                table: "CoBuyerLogs",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "CoBuyerLogs",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "CoBuyerLogs",
                type: "NVARCHAR(300)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OfferDocuments_UserDocuments_DocumentId",
                table: "OfferDocuments",
                column: "DocumentId",
                principalTable: "UserDocuments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
