using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class lograblefix1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserLogs",
                table: "UserLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserDocumentLogs",
                table: "UserDocumentLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OfferLogs",
                table: "OfferLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OfferDocumentLog",
                table: "OfferDocumentLog");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OfferContingencyLogs",
                table: "OfferContingencyLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HomeSearchPreferenceLogs",
                table: "HomeSearchPreferenceLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EscalationClauseLogs",
                table: "EscalationClauseLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DefinitionLogs",
                table: "DefinitionLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DefinitionDetailLogs",
                table: "DefinitionDetailLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BuyerLogs",
                table: "BuyerLogs");

            migrationBuilder.RenameTable(
                name: "UserLogs",
                newName: "LogUsers");

            migrationBuilder.RenameTable(
                name: "UserDocumentLogs",
                newName: "LogUserDocuments");

            migrationBuilder.RenameTable(
                name: "OfferLogs",
                newName: "LogOffers");

            migrationBuilder.RenameTable(
                name: "OfferDocumentLog",
                newName: "LogOfferDocuments");

            migrationBuilder.RenameTable(
                name: "OfferContingencyLogs",
                newName: "LogOfferContingencys");

            migrationBuilder.RenameTable(
                name: "HomeSearchPreferenceLogs",
                newName: "LogHomeSearchPreferences");

            migrationBuilder.RenameTable(
                name: "EscalationClauseLogs",
                newName: "LogEscalationClauses");

            migrationBuilder.RenameTable(
                name: "DefinitionLogs",
                newName: "LogDefinitions");

            migrationBuilder.RenameTable(
                name: "DefinitionDetailLogs",
                newName: "LogDefinitionDetails");

            migrationBuilder.RenameTable(
                name: "BuyerLogs",
                newName: "LogBuyers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogUsers",
                table: "LogUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogUserDocuments",
                table: "LogUserDocuments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogOffers",
                table: "LogOffers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogOfferDocuments",
                table: "LogOfferDocuments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogOfferContingencys",
                table: "LogOfferContingencys",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogHomeSearchPreferences",
                table: "LogHomeSearchPreferences",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogEscalationClauses",
                table: "LogEscalationClauses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogDefinitions",
                table: "LogDefinitions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogDefinitionDetails",
                table: "LogDefinitionDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LogBuyers",
                table: "LogBuyers",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_LogUsers",
                table: "LogUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LogUserDocuments",
                table: "LogUserDocuments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LogOffers",
                table: "LogOffers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LogOfferDocuments",
                table: "LogOfferDocuments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LogOfferContingencys",
                table: "LogOfferContingencys");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LogHomeSearchPreferences",
                table: "LogHomeSearchPreferences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LogEscalationClauses",
                table: "LogEscalationClauses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LogDefinitions",
                table: "LogDefinitions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LogDefinitionDetails",
                table: "LogDefinitionDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LogBuyers",
                table: "LogBuyers");

            migrationBuilder.RenameTable(
                name: "LogUsers",
                newName: "UserLogs");

            migrationBuilder.RenameTable(
                name: "LogUserDocuments",
                newName: "UserDocumentLogs");

            migrationBuilder.RenameTable(
                name: "LogOffers",
                newName: "OfferLogs");

            migrationBuilder.RenameTable(
                name: "LogOfferDocuments",
                newName: "OfferDocumentLog");

            migrationBuilder.RenameTable(
                name: "LogOfferContingencys",
                newName: "OfferContingencyLogs");

            migrationBuilder.RenameTable(
                name: "LogHomeSearchPreferences",
                newName: "HomeSearchPreferenceLogs");

            migrationBuilder.RenameTable(
                name: "LogEscalationClauses",
                newName: "EscalationClauseLogs");

            migrationBuilder.RenameTable(
                name: "LogDefinitions",
                newName: "DefinitionLogs");

            migrationBuilder.RenameTable(
                name: "LogDefinitionDetails",
                newName: "DefinitionDetailLogs");

            migrationBuilder.RenameTable(
                name: "LogBuyers",
                newName: "BuyerLogs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserLogs",
                table: "UserLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserDocumentLogs",
                table: "UserDocumentLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OfferLogs",
                table: "OfferLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OfferDocumentLog",
                table: "OfferDocumentLog",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OfferContingencyLogs",
                table: "OfferContingencyLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HomeSearchPreferenceLogs",
                table: "HomeSearchPreferenceLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EscalationClauseLogs",
                table: "EscalationClauseLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DefinitionLogs",
                table: "DefinitionLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DefinitionDetailLogs",
                table: "DefinitionDetailLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BuyerLogs",
                table: "BuyerLogs",
                column: "Id");
        }
    }
}
