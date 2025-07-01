using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OpenRealtor.Persistence.Migrations.mssql
{
    /// <inheritdoc />
    public partial class seeddatadefinition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DefinitionDetailLogs",
                columns: new[] { "Id", "DefinitionId", "Description", "DmlDate", "DmlType", "DmlUserId", "IsActive", "Key", "Order", "Value" },
                values: new object[,]
                {
                    { new Guid("0a13956b-51c6-4a3f-b41a-948b4e99ad7e"), new Guid("03b8aa94-bd14-4633-90b4-eced36cfeee8"), "Townhome", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "3", (short)0, "Townhome" },
                    { new Guid("0a177a64-c329-4df4-9352-f18b8a5eab52"), new Guid("03b8aa94-bd14-4633-90b4-eced36cfeee8"), "Multi-family", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "5", (short)0, "Multi-family" },
                    { new Guid("1ac3b572-5d4a-4f83-8b9a-c1c8dc4ae295"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Pool", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "02", (short)0, "Pool" },
                    { new Guid("1b683c10-907c-4fc0-9997-a8445df1ff33"), new Guid("ecd8ad9b-5d47-4d37-84f5-f19f5d403808"), "New", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "1", (short)0, "New" },
                    { new Guid("21b50357-11d0-4422-90bc-5a2f72809e61"), new Guid("03b8aa94-bd14-4633-90b4-eced36cfeee8"), "Condo/Co-op", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "2", (short)0, "Condo/Co-op" },
                    { new Guid("22281c70-0b17-4b4c-88b9-335a46291865"), new Guid("0507800f-fd7a-4948-9089-9957527f158e"), "6-12 months", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "04", (short)0, "6-12 months" },
                    { new Guid("2e3828e0-c173-4c42-808b-4894f7be6d90"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Home Office", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "012", (short)0, "Home Office" },
                    { new Guid("334b03dc-623e-4058-85fd-f61ae85d5cba"), new Guid("03b8aa94-bd14-4633-90b4-eced36cfeee8"), "Manufactured", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "5", (short)0, "Manufactured" },
                    { new Guid("4ab03f8c-f391-4e5b-9ff9-264cca3f6b8e"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Finished Basement", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "06", (short)0, "Finished Basement" },
                    { new Guid("67117171-06ca-416b-a48d-e472b41ccb8b"), new Guid("0507800f-fd7a-4948-9089-9957527f158e"), "12+ months", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "05", (short)0, "12+ months" },
                    { new Guid("6723f442-1d8b-48e6-b7c3-e42a6355cea1"), new Guid("0507800f-fd7a-4948-9089-9957527f158e"), "3-6 months", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "03", (short)0, "3-6 months" },
                    { new Guid("71d06b9a-638c-45e2-b5d4-3910c78a9dcb"), new Guid("0507800f-fd7a-4948-9089-9957527f158e"), "1-3 months", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "02", (short)0, "1-3 months" },
                    { new Guid("7ebcfd83-3b2d-42c3-9205-30cf64637ce5"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Large Kitchen", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "09", (short)0, "Large Kitchen" },
                    { new Guid("7f36c49a-beb3-4cd8-bc72-b2df92ab2df2"), new Guid("03b8aa94-bd14-4633-90b4-eced36cfeee8"), "Lot/Land", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "4", (short)0, "Lot/Land" },
                    { new Guid("8bf4c793-e9f9-41a4-b0fb-4b645d92a1ad"), new Guid("0507800f-fd7a-4948-9089-9957527f158e"), "I'm just exploring", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "0", (short)0, "I'm just exploring" },
                    { new Guid("8e00d44a-00f8-445a-8bdf-73b0a82f2d10"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Fenced Backyard", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "013", (short)0, "Fenced Backyard" },
                    { new Guid("92a63c12-882b-4dd4-9ae2-02a582b04865"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Central Air", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "05", (short)0, "Central Air" },
                    { new Guid("9392a3ce-781a-43f0-ad0b-3fb8a194cfce"), new Guid("0507800f-fd7a-4948-9089-9957527f158e"), "Within a month", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "01", (short)0, "Within a month" },
                    { new Guid("a6b7ec5f-1329-4a6e-b54a-d56e44799d36"), new Guid("03b8aa94-bd14-4633-90b4-eced36cfeee8"), "House", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "1", (short)0, "House" },
                    { new Guid("abef4391-0e90-4d91-95c2-46db8da0a115"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Patio/Porch", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "08", (short)0, "Patio/Porch" },
                    { new Guid("b3a7af3a-74f0-4b3d-a7e7-8856805dff66"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Outdoor Space", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "03", (short)0, "Outdoor Space" },
                    { new Guid("b50c98c4-b00c-4bc8-8d3b-736c4982d72a"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Garage", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "01", (short)0, "Garage" },
                    { new Guid("b74b230d-1b50-4a3b-b69e-ff3fb7ea2c6c"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Good School District", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "011", (short)0, "Good School District" },
                    { new Guid("c6486e69-75c7-4034-bfe0-7d89ef1fbb2f"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Hardwood Floor", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "010", (short)0, "Hardwood Floor" },
                    { new Guid("c92dd29e-0d8a-4a5f-a31e-72b7a9c1dd1b"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Open Floor Plan", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "07", (short)0, "Open Floor Plan" },
                    { new Guid("cb310ca1-df0b-4ef5-833d-96a95cb9c9d8"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "No HOA", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "016", (short)0, "No HOA" },
                    { new Guid("d48c35a2-3f0b-4b86-b6b7-5d52e6ad653d"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "View", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "04", (short)0, "View" },
                    { new Guid("e83ac68c-798a-4a3f-9314-8bb7bb4ee97f"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Recently Built", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "015", (short)0, "Recently Built" },
                    { new Guid("f2a5ad52-6387-44d4-8e14-c6595ab4fdf4"), new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "Fireplace", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "014", (short)0, "Fireplace" }
                });

            migrationBuilder.InsertData(
                table: "DefinitionLogs",
                columns: new[] { "Id", "Description", "DmlDate", "DmlType", "DmlUserId", "IsActive", "Value" },
                values: new object[,]
                {
                    { new Guid("03b8aa94-bd14-4633-90b4-eced36cfeee8"), "HomePreferenceHomeTypeKey", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HomePreferenceHomeTypeKey" },
                    { new Guid("0507800f-fd7a-4948-9089-9957527f158e"), "HomePreferenceBuyingTimeFrameKey", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HomePreferenceBuyingTimeFrameKey" },
                    { new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"), "HomePreferenceOptionKey", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HomePreferenceOptionKey" },
                    { new Guid("ecd8ad9b-5d47-4d37-84f5-f19f5d403808"), "HomePreferenceStatusKey", new DateTime(2025, 2, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "I", 1L, true, "HomePreferenceStatusKey" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("0a13956b-51c6-4a3f-b41a-948b4e99ad7e"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("0a177a64-c329-4df4-9352-f18b8a5eab52"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("1ac3b572-5d4a-4f83-8b9a-c1c8dc4ae295"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("1b683c10-907c-4fc0-9997-a8445df1ff33"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("21b50357-11d0-4422-90bc-5a2f72809e61"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("22281c70-0b17-4b4c-88b9-335a46291865"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("2e3828e0-c173-4c42-808b-4894f7be6d90"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("334b03dc-623e-4058-85fd-f61ae85d5cba"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("4ab03f8c-f391-4e5b-9ff9-264cca3f6b8e"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("67117171-06ca-416b-a48d-e472b41ccb8b"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("6723f442-1d8b-48e6-b7c3-e42a6355cea1"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("71d06b9a-638c-45e2-b5d4-3910c78a9dcb"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("7ebcfd83-3b2d-42c3-9205-30cf64637ce5"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("7f36c49a-beb3-4cd8-bc72-b2df92ab2df2"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("8bf4c793-e9f9-41a4-b0fb-4b645d92a1ad"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("8e00d44a-00f8-445a-8bdf-73b0a82f2d10"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("92a63c12-882b-4dd4-9ae2-02a582b04865"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("9392a3ce-781a-43f0-ad0b-3fb8a194cfce"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("a6b7ec5f-1329-4a6e-b54a-d56e44799d36"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("abef4391-0e90-4d91-95c2-46db8da0a115"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("b3a7af3a-74f0-4b3d-a7e7-8856805dff66"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("b50c98c4-b00c-4bc8-8d3b-736c4982d72a"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("b74b230d-1b50-4a3b-b69e-ff3fb7ea2c6c"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("c6486e69-75c7-4034-bfe0-7d89ef1fbb2f"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("c92dd29e-0d8a-4a5f-a31e-72b7a9c1dd1b"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("cb310ca1-df0b-4ef5-833d-96a95cb9c9d8"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("d48c35a2-3f0b-4b86-b6b7-5d52e6ad653d"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("e83ac68c-798a-4a3f-9314-8bb7bb4ee97f"));

            migrationBuilder.DeleteData(
                table: "DefinitionDetailLogs",
                keyColumn: "Id",
                keyValue: new Guid("f2a5ad52-6387-44d4-8e14-c6595ab4fdf4"));

            migrationBuilder.DeleteData(
                table: "DefinitionLogs",
                keyColumn: "Id",
                keyValue: new Guid("03b8aa94-bd14-4633-90b4-eced36cfeee8"));

            migrationBuilder.DeleteData(
                table: "DefinitionLogs",
                keyColumn: "Id",
                keyValue: new Guid("0507800f-fd7a-4948-9089-9957527f158e"));

            migrationBuilder.DeleteData(
                table: "DefinitionLogs",
                keyColumn: "Id",
                keyValue: new Guid("146dafe9-3ba3-4c2a-a973-5916ced7c5e1"));

            migrationBuilder.DeleteData(
                table: "DefinitionLogs",
                keyColumn: "Id",
                keyValue: new Guid("ecd8ad9b-5d47-4d37-84f5-f19f5d403808"));
        }
    }
}
