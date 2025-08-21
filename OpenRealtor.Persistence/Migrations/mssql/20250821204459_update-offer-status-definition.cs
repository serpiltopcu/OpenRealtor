using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class updateofferstatusdefinition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("0fb6b4cb-6608-4f56-a6e4-bb3204c6930d"),
                columns: new[] { "Description", "Key", "Value" },
                values: new object[] { "Received", "RC", "Received" });

            migrationBuilder.UpdateData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("669d5182-3a9a-45e4-8f1b-b1214e4fb0ec"),
                columns: new[] { "Description", "Key", "Value" },
                values: new object[] { "Submitted", "S", "Submitted" });

            migrationBuilder.UpdateData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("9003d91b-3d82-48a9-a8e8-60502a766e3d"),
                columns: new[] { "Description", "Key", "Value" },
                values: new object[] { "Accepted", "A", "Accepted" });

            migrationBuilder.UpdateData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("b818f3da-338f-4e1e-b651-d44b13d8c699"),
                columns: new[] { "Description", "Key", "Value" },
                values: new object[] { "Rejected", "RJ", "Rejected" });

            migrationBuilder.InsertData(
                table: "DefinitionDetails",
                columns: new[] { "Id", "DefinitionId", "Description", "DmlDate", "DmlType", "DmlUserId", "IsActive", "Key", "Order", "Value" },
                values: new object[,]
                {
                    { new Guid("6bc6931e-9746-4f4e-8e64-e4e862a9a630"), new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "AcceptedAsBackup", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "AB", (short)0, "AcceptedAsBackup" },
                    { new Guid("d7729dda-7b88-4917-abac-969c09ae1628"), new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "Draft", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "D", (short)0, "Draft" },
                    { new Guid("d86fbf95-8421-446f-9a17-bcfe8fedf214"), new Guid("853935ea-1555-4dc6-851f-25a7356a06a5"), "CounterOffer", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "CO", (short)0, "CounterOffer" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("6bc6931e-9746-4f4e-8e64-e4e862a9a630"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("d7729dda-7b88-4917-abac-969c09ae1628"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("d86fbf95-8421-446f-9a17-bcfe8fedf214"));

            migrationBuilder.UpdateData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("0fb6b4cb-6608-4f56-a6e4-bb3204c6930d"),
                columns: new[] { "Description", "Key", "Value" },
                values: new object[] { "Pending", "Pending", "Pending" });

            migrationBuilder.UpdateData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("669d5182-3a9a-45e4-8f1b-b1214e4fb0ec"),
                columns: new[] { "Description", "Key", "Value" },
                values: new object[] { "Accepted", "Accepted", "Accepted" });

            migrationBuilder.UpdateData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("9003d91b-3d82-48a9-a8e8-60502a766e3d"),
                columns: new[] { "Description", "Key", "Value" },
                values: new object[] { "Rejected", "Rejected", "Rejected" });

            migrationBuilder.UpdateData(
                table: "DefinitionDetails",
                keyColumn: "Id",
                keyValue: new Guid("b818f3da-338f-4e1e-b651-d44b13d8c699"),
                columns: new[] { "Description", "Key", "Value" },
                values: new object[] { "Withdrawn", "Withdrawn", "Withdrawn" });
        }
    }
}
