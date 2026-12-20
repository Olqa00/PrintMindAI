using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintMindAI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPricing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CostSnapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Input = table.Column<string>(type: "jsonb", nullable: false),
                    Result = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostSnapshots", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PricingRates",
                columns: table => new
                {
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Currency = table.Column<string>(type: "text", nullable: false),
                    PrinterId = table.Column<Guid>(type: "uuid", nullable: false),
                    Tariff = table.Column<decimal>(type: "numeric", nullable: true),
                    LaborRate = table.Column<decimal>(type: "numeric", nullable: true),
                    WearRate = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingRates", x => new { x.OwnerId, x.Currency, x.PrinterId });
                });

            migrationBuilder.CreateIndex(
                name: "IX_CostSnapshots_OwnerId_CreatedAtUtc",
                table: "CostSnapshots",
                columns: new[] { "OwnerId", "CreatedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CostSnapshots");

            migrationBuilder.DropTable(
                name: "PricingRates");
        }
    }
}
