using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenRealtor.Persistence.migrations.mssql
{
    /// <inheritdoc />
    public partial class offercontingencydetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "DefectAllowance",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "FromDate",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "IsDefectAllowance",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "StatusKey",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "ToDate",
                table: "OfferContingencies");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "_LogOfferContingencys");

            migrationBuilder.DropColumn(
                name: "DefectAllowance",
                table: "_LogOfferContingencys");

            migrationBuilder.DropColumn(
                name: "FromDate",
                table: "_LogOfferContingencys");

            migrationBuilder.DropColumn(
                name: "IsDefectAllowance",
                table: "_LogOfferContingencys");

            migrationBuilder.DropColumn(
                name: "StatusKey",
                table: "_LogOfferContingencys");

            migrationBuilder.DropColumn(
                name: "ToDate",
                table: "_LogOfferContingencys");

            migrationBuilder.CreateTable(
                name: "_LogOfferContingencyDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferContingencyDetailId = table.Column<long>(type: "bigint", nullable: false),
                    ParameterTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ParameterValue = table.Column<string>(type: "NVARCHAR(500)", nullable: true),
                    StatusKey = table.Column<string>(type: "NVARCHAR(20)", nullable: true),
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
                    table.PrimaryKey("PK__LogOfferContingencyDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfferContingencyDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferContingencyId = table.Column<long>(type: "bigint", nullable: false),
                    ParameterTypeKey = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    ParameterValue = table.Column<string>(type: "NVARCHAR(500)", nullable: true),
                    StatusKey = table.Column<string>(type: "NVARCHAR(20)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlUserId = table.Column<long>(type: "bigint", nullable: true),
                    DmlDate = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false, defaultValueSql: "GETDATE()"),
                    DmlType = table.Column<string>(type: "NVARCHAR(10)", nullable: false, defaultValue: "I")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferContingencyDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferContingencyDetails_OfferContingencies_OfferContingencyId",
                        column: x => x.OfferContingencyId,
                        principalTable: "OfferContingencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OfferContingencyDetails_OfferContingencyId",
                table: "OfferContingencyDetails",
                column: "OfferContingencyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "_LogOfferContingencyDetails");

            migrationBuilder.DropTable(
                name: "OfferContingencyDetails");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "OfferContingencies",
                type: "NVARCHAR(300)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DefectAllowance",
                table: "OfferContingencies",
                type: "DECIMAL(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FromDate",
                table: "OfferContingencies",
                type: "DATETIME2(0)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDefectAllowance",
                table: "OfferContingencies",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusKey",
                table: "OfferContingencies",
                type: "NVARCHAR(20)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ToDate",
                table: "OfferContingencies",
                type: "DATETIME2(0)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "_LogOfferContingencys",
                type: "NVARCHAR(300)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DefectAllowance",
                table: "_LogOfferContingencys",
                type: "DECIMAL(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FromDate",
                table: "_LogOfferContingencys",
                type: "DATETIME2(0)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDefectAllowance",
                table: "_LogOfferContingencys",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusKey",
                table: "_LogOfferContingencys",
                type: "NVARCHAR(20)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ToDate",
                table: "_LogOfferContingencys",
                type: "DATETIME2(0)",
                nullable: true);
        }
    }
}
