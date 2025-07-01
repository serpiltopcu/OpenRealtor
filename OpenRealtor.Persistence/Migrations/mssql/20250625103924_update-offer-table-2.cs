using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class updateoffertable2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Offers_Users_UserId",
                table: "Offers");

            migrationBuilder.DropForeignKey(
                name: "FK_Offers_Users_UserId1",
                table: "Offers");

            migrationBuilder.DropTable(
                name: "OfferDetailLogs");

            migrationBuilder.DropIndex(
                name: "IX_Offers_UserId1",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "DownPayment",
                table: "OfferLogs");

            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "OfferLogs");

            migrationBuilder.DropColumn(
                name: "UseLoan",
                table: "OfferLogs");

            migrationBuilder.DropColumn(
                name: "WillBuyWithSomeoneElse",
                table: "OfferLogs");

            migrationBuilder.RenameColumn(
                name: "PropertyUsingType",
                table: "OfferLogs",
                newName: "PropertyUsingTypeKey");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "Offers",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "ClosingTime",
                table: "OfferLogs",
                type: "NVARCHAR(50)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DownPaymentPercent",
                table: "OfferLogs",
                type: "INT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OfferValidityTime",
                table: "OfferLogs",
                type: "NVARCHAR(30)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PayOptionTypeKey",
                table: "OfferLogs",
                type: "NVARCHAR(30)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "OfferDocuments",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<long>(
                name: "CreatedByUserId",
                table: "OfferDocuments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "OfferDocuments",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DmlDate",
                table: "OfferDocuments",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "DmlType",
                table: "OfferDocuments",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<long>(
                name: "DmlUserId",
                table: "OfferDocuments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CreatedByUserId",
                table: "OfferDocumentLog",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "OfferDocumentLog",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DmlDate",
                table: "OfferDocumentLog",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "DmlType",
                table: "OfferDocumentLog",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<long>(
                name: "DmlUserId",
                table: "OfferDocumentLog",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CreatedByUserId",
                table: "OfferContingencyLogs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "OfferContingencyLogs",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DmlDate",
                table: "OfferContingencyLogs",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "DmlType",
                table: "OfferContingencyLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<long>(
                name: "DmlUserId",
                table: "OfferContingencyLogs",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "OfferContingencyLogs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "CreatedByUserId",
                table: "OfferContingencies",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "OfferContingencies",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DmlDate",
                table: "OfferContingencies",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "DmlType",
                table: "OfferContingencies",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<long>(
                name: "DmlUserId",
                table: "OfferContingencies",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "OfferContingencies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "EscalationClauses",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<long>(
                name: "CreatedByUserId",
                table: "EscalationClauses",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "EscalationClauses",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DmlDate",
                table: "EscalationClauses",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "DmlType",
                table: "EscalationClauses",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<long>(
                name: "DmlUserId",
                table: "EscalationClauses",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "EscalationClauseLogs",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<long>(
                name: "CreatedByUserId",
                table: "EscalationClauseLogs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "EscalationClauseLogs",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DmlDate",
                table: "EscalationClauseLogs",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "DmlType",
                table: "EscalationClauseLogs",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<long>(
                name: "DmlUserId",
                table: "EscalationClauseLogs",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "CoBuyers",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<long>(
                name: "CreatedByUserId",
                table: "CoBuyers",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "CoBuyers",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DmlDate",
                table: "CoBuyers",
                type: "DATETIME2(0)",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "DmlType",
                table: "CoBuyers",
                type: "NVARCHAR(10)",
                nullable: false,
                defaultValue: "I");

            migrationBuilder.AddColumn<long>(
                name: "DmlUserId",
                table: "CoBuyers",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Buyers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    FirstName = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    LastName = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Address = table.Column<string>(type: "NVARCHAR(300)", nullable: true),
                    SignatureBase64 = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    SignatureDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: true),
                    OfferId1 = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buyers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Buyers_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Buyers_Offers_OfferId1",
                        column: x => x.OfferId1,
                        principalTable: "Offers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CoBuyerLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    FirstName = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    LastName = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    Address = table.Column<string>(type: "NVARCHAR(300)", nullable: true),
                    SignatureBase64 = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    SignatureDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: true),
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
                    table.PrimaryKey("PK_CoBuyerLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Buyers_OfferId",
                table: "Buyers",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_Buyers_OfferId1",
                table: "Buyers",
                column: "OfferId1",
                unique: true,
                filter: "[OfferId1] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_Users_UserId",
                table: "Offers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Offers_Users_UserId",
                table: "Offers");

            migrationBuilder.DropTable(
                name: "Buyers");

            migrationBuilder.DropTable(
                name: "CoBuyerLogs");

            migrationBuilder.DropColumn(
                name: "ClosingTime",
                table: "OfferLogs");

            migrationBuilder.DropColumn(
                name: "DownPaymentPercent",
                table: "OfferLogs");

            migrationBuilder.DropColumn(
                name: "OfferValidityTime",
                table: "OfferLogs");

            migrationBuilder.DropColumn(
                name: "PayOptionTypeKey",
                table: "OfferLogs");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "DmlDate",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "DmlType",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "DmlUserId",
                table: "OfferDocuments");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "OfferDocumentLog");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "OfferDocumentLog");

            migrationBuilder.DropColumn(
                name: "DmlDate",
                table: "OfferDocumentLog");

            migrationBuilder.DropColumn(
                name: "DmlType",
                table: "OfferDocumentLog");

            migrationBuilder.DropColumn(
                name: "DmlUserId",
                table: "OfferDocumentLog");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "OfferContingencyLogs");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "OfferContingencyLogs");

            migrationBuilder.DropColumn(
                name: "DmlDate",
                table: "OfferContingencyLogs");

            migrationBuilder.DropColumn(
                name: "DmlType",
                table: "OfferContingencyLogs");

            migrationBuilder.DropColumn(
                name: "DmlUserId",
                table: "OfferContingencyLogs");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "OfferContingencyLogs");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "DmlDate",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "DmlType",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "DmlUserId",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "EscalationClauses");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "EscalationClauses");

            migrationBuilder.DropColumn(
                name: "DmlDate",
                table: "EscalationClauses");

            migrationBuilder.DropColumn(
                name: "DmlType",
                table: "EscalationClauses");

            migrationBuilder.DropColumn(
                name: "DmlUserId",
                table: "EscalationClauses");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "EscalationClauseLogs");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "EscalationClauseLogs");

            migrationBuilder.DropColumn(
                name: "DmlDate",
                table: "EscalationClauseLogs");

            migrationBuilder.DropColumn(
                name: "DmlType",
                table: "EscalationClauseLogs");

            migrationBuilder.DropColumn(
                name: "DmlUserId",
                table: "EscalationClauseLogs");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "CoBuyers");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "CoBuyers");

            migrationBuilder.DropColumn(
                name: "DmlDate",
                table: "CoBuyers");

            migrationBuilder.DropColumn(
                name: "DmlType",
                table: "CoBuyers");

            migrationBuilder.DropColumn(
                name: "DmlUserId",
                table: "CoBuyers");

            migrationBuilder.RenameColumn(
                name: "PropertyUsingTypeKey",
                table: "OfferLogs",
                newName: "PropertyUsingType");

            migrationBuilder.AlterColumn<long>(
                name: "UserId",
                table: "Offers",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UserId1",
                table: "Offers",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DownPayment",
                table: "OfferLogs",
                type: "INT",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "OfferLogs",
                type: "DATETIME2(0)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "UseLoan",
                table: "OfferLogs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "WillBuyWithSomeoneElse",
                table: "OfferLogs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "OfferDocuments",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "EscalationClauses",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "EscalationClauseLogs",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "CoBuyers",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.CreateTable(
                name: "OfferDetailLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DefectAllowanceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DmlDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DmlType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionRevokeDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LoanApplicationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LoanCommitmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LogType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    PestInspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PestInspectionRevokeDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferDetailLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Offers_UserId1",
                table: "Offers",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_Users_UserId",
                table: "Offers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_Users_UserId1",
                table: "Offers",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
