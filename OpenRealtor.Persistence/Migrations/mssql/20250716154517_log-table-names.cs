using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class logtablenames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                newName: "_LogUsers");

            migrationBuilder.RenameTable(
                name: "LogUserDocuments",
                newName: "_LogUserDocuments");

            migrationBuilder.RenameTable(
                name: "LogOffers",
                newName: "_LogOffers");

            migrationBuilder.RenameTable(
                name: "LogOfferDocuments",
                newName: "_LogOfferDocuments");

            migrationBuilder.RenameTable(
                name: "LogOfferContingencys",
                newName: "_LogOfferContingencys");

            migrationBuilder.RenameTable(
                name: "LogHomeSearchPreferences",
                newName: "_LogHomeSearchPreferences");

            migrationBuilder.RenameTable(
                name: "LogEscalationClauses",
                newName: "_LogEscalationClauses");

            migrationBuilder.RenameTable(
                name: "LogDefinitions",
                newName: "_LogDefinitions");

            migrationBuilder.RenameTable(
                name: "LogDefinitionDetails",
                newName: "_LogDefinitionDetails");

            migrationBuilder.RenameTable(
                name: "LogBuyers",
                newName: "_LogBuyers");

            migrationBuilder.AddColumn<string>(
                name: "ProviderTypeKey",
                table: "Users",
                type: "NVARCHAR(15)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "_LogUsers",
                type: "NVARCHAR(15)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogUsers",
                table: "_LogUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogUserDocuments",
                table: "_LogUserDocuments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogOffers",
                table: "_LogOffers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogOfferDocuments",
                table: "_LogOfferDocuments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogOfferContingencys",
                table: "_LogOfferContingencys",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogHomeSearchPreferences",
                table: "_LogHomeSearchPreferences",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogEscalationClauses",
                table: "_LogEscalationClauses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogDefinitions",
                table: "_LogDefinitions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogDefinitionDetails",
                table: "_LogDefinitionDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__LogBuyers",
                table: "_LogBuyers",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK__LogUsers",
                table: "_LogUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK__LogUserDocuments",
                table: "_LogUserDocuments");

            migrationBuilder.DropPrimaryKey(
                name: "PK__LogOffers",
                table: "_LogOffers");

            migrationBuilder.DropPrimaryKey(
                name: "PK__LogOfferDocuments",
                table: "_LogOfferDocuments");

            migrationBuilder.DropPrimaryKey(
                name: "PK__LogOfferContingencys",
                table: "_LogOfferContingencys");

            migrationBuilder.DropPrimaryKey(
                name: "PK__LogHomeSearchPreferences",
                table: "_LogHomeSearchPreferences");

            migrationBuilder.DropPrimaryKey(
                name: "PK__LogEscalationClauses",
                table: "_LogEscalationClauses");

            migrationBuilder.DropPrimaryKey(
                name: "PK__LogDefinitions",
                table: "_LogDefinitions");

            migrationBuilder.DropPrimaryKey(
                name: "PK__LogDefinitionDetails",
                table: "_LogDefinitionDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK__LogBuyers",
                table: "_LogBuyers");

            migrationBuilder.DropColumn(
                name: "ProviderTypeKey",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "_LogUsers");

            migrationBuilder.RenameTable(
                name: "_LogUsers",
                newName: "LogUsers");

            migrationBuilder.RenameTable(
                name: "_LogUserDocuments",
                newName: "LogUserDocuments");

            migrationBuilder.RenameTable(
                name: "_LogOffers",
                newName: "LogOffers");

            migrationBuilder.RenameTable(
                name: "_LogOfferDocuments",
                newName: "LogOfferDocuments");

            migrationBuilder.RenameTable(
                name: "_LogOfferContingencys",
                newName: "LogOfferContingencys");

            migrationBuilder.RenameTable(
                name: "_LogHomeSearchPreferences",
                newName: "LogHomeSearchPreferences");

            migrationBuilder.RenameTable(
                name: "_LogEscalationClauses",
                newName: "LogEscalationClauses");

            migrationBuilder.RenameTable(
                name: "_LogDefinitions",
                newName: "LogDefinitions");

            migrationBuilder.RenameTable(
                name: "_LogDefinitionDetails",
                newName: "LogDefinitionDetails");

            migrationBuilder.RenameTable(
                name: "_LogBuyers",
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
    }
}
