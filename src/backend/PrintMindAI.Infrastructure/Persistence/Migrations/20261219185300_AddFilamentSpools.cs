using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintMindAI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFilamentSpools : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FilamentSpools",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Manufacturer = table.Column<string>(type: "text", nullable: false),
                    MaterialType = table.Column<string>(type: "text", nullable: false),
                    ColorName = table.Column<string>(type: "text", nullable: false),
                    ProductLine = table.Column<string>(type: "text", nullable: true),
                    ColorHex = table.Column<string>(type: "text", nullable: true),
                    StorageLocation = table.Column<string>(type: "text", nullable: true),
                    OpenedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    Currency = table.Column<string>(type: "text", nullable: false),
                    PurchasePrice = table.Column<decimal>(type: "numeric", nullable: true),
                    InitialWeightGrams = table.Column<decimal>(type: "numeric", nullable: false),
                    RemainingWeightGrams = table.Column<decimal>(type: "numeric", nullable: false),
                    LowStockThresholdGrams = table.Column<decimal>(type: "numeric", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ArchivedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FilamentSpools", x => x.Id);
                    table.CheckConstraint("CK_Spool_Currency", "\"Currency\" IN ('PLN', 'EUR', 'USD')");
                    table.CheckConstraint("CK_Spool_Price", "\"PurchasePrice\" >= 0 AND \"PurchasePrice\" = round(\"PurchasePrice\", 2)");
                    table.CheckConstraint("CK_Spool_Threshold", "\"LowStockThresholdGrams\" BETWEEN 0 AND \"InitialWeightGrams\"");
                    table.CheckConstraint("CK_Spool_Weight", "\"InitialWeightGrams\" > 0 AND \"RemainingWeightGrams\" BETWEEN 0 AND \"InitialWeightGrams\"");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FilamentSpools_OwnerId_ArchivedAtUtc",
                table: "FilamentSpools",
                columns: new[] { "OwnerId", "ArchivedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FilamentSpools");
        }
    }
}
