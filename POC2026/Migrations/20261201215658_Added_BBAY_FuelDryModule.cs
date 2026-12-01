using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POC2026.Migrations;

/// <inheritdoc />
public partial class _20261201215658_Added_BBAY_FuelDryModule : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BBAYCrossCampaignRules",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                MinimumFuelAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                MinimumFuelCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                TargetDryCategory = table.Column<int>(type: "int", nullable: false),
                DiscountPercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                ValidUntil = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BBAYCrossCampaignRules", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "BBAYDailyShiftSummaries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ShiftDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CompletedSaleCount = table.Column<int>(type: "int", nullable: false),
                TotalFuelLiters = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                TotalFuelGrossAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                TotalFuelGrossCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                TotalDryGrossAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                TotalDryGrossCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                TotalDiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                TotalDiscountCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                TotalNetAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                TotalNetCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BBAYDailyShiftSummaries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "BBAYSales",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ReceiptNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                AppliedCampaignRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                AppliedCampaignName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                TotalFuelAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                TotalFuelCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                TotalDryGrossAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                TotalDryGrossCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                TotalDiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                TotalDiscountCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                NetPayableAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                NetPayableCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BBAYSales", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "BBAYDrySaleLines",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SaleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                ProductName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Category = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPriceAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                UnitPriceCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                GrossAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                GrossCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                DiscountCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                NetAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                NetCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BBAYDrySaleLines", x => x.Id);
                table.ForeignKey(
                    name: "FK_BBAYDrySaleLines_BBAYSales_SaleId",
                    column: x => x.SaleId,
                    principalTable: "BBAYSales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BBAYFuelSaleLines",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SaleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FuelType = table.Column<int>(type: "int", nullable: false),
                PumpNumber = table.Column<int>(type: "int", nullable: false),
                Liters = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                UnitPriceAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                UnitPriceCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                LineTotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                LineTotalCurrency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BBAYFuelSaleLines", x => x.Id);
                table.ForeignKey(
                    name: "FK_BBAYFuelSaleLines_BBAYSales_SaleId",
                    column: x => x.SaleId,
                    principalTable: "BBAYSales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BBAYCrossCampaignRules_IsActive_ValidFrom_ValidUntil",
            table: "BBAYCrossCampaignRules",
            columns: new[] { "IsActive", "ValidFrom", "ValidUntil" });

        migrationBuilder.CreateIndex(
            name: "IX_BBAYDailyShiftSummaries_ShiftDate",
            table: "BBAYDailyShiftSummaries",
            column: "ShiftDate",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_BBAYDrySaleLines_SaleId",
            table: "BBAYDrySaleLines",
            column: "SaleId");

        migrationBuilder.CreateIndex(
            name: "IX_BBAYFuelSaleLines_SaleId",
            table: "BBAYFuelSaleLines",
            column: "SaleId");

        migrationBuilder.CreateIndex(
            name: "IX_BBAYSales_ReceiptNumber",
            table: "BBAYSales",
            column: "ReceiptNumber",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BBAYCrossCampaignRules");

        migrationBuilder.DropTable(
            name: "BBAYDailyShiftSummaries");

        migrationBuilder.DropTable(
            name: "BBAYDrySaleLines");

        migrationBuilder.DropTable(
            name: "BBAYFuelSaleLines");

        migrationBuilder.DropTable(
            name: "BBAYSales");
    }
}
