using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintMindAI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPrinters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Printers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Manufacturer = table.Column<string>(type: "text", nullable: false),
                    Model = table.Column<string>(type: "text", nullable: false),
                    WidthMm = table.Column<decimal>(type: "numeric", nullable: false),
                    DepthMm = table.Column<decimal>(type: "numeric", nullable: false),
                    HeightMm = table.Column<decimal>(type: "numeric", nullable: false),
                    DefaultPowerWatts = table.Column<decimal>(type: "numeric", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ArchivedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Printers", x => x.Id);
                    table.CheckConstraint("CK_Printer_Power", "\"DefaultPowerWatts\" > 0");
                    table.CheckConstraint("CK_Printer_Volume", "\"WidthMm\" > 0 AND \"DepthMm\" > 0 AND \"HeightMm\" > 0");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Printers_OwnerId_ArchivedAtUtc",
                table: "Printers",
                columns: new[] { "OwnerId", "ArchivedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Printers");
        }
    }
}
