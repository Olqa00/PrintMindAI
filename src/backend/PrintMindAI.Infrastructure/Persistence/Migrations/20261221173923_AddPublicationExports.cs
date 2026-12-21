using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintMindAI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPublicationExports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PublicationExports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    DraftId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Language = table.Column<string>(type: "text", nullable: false),
                    Platform = table.Column<string>(type: "text", nullable: false),
                    Settings = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicationExports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PublicationExports_ListingRevisions_DraftId_Version",
                        columns: x => new { x.DraftId, x.Version },
                        principalTable: "ListingRevisions",
                        principalColumns: new[] { "DraftId", "Version" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PublicationExports_DraftId_Version",
                table: "PublicationExports",
                columns: new[] { "DraftId", "Version" });

            migrationBuilder.CreateIndex(
                name: "IX_PublicationExports_OwnerId_DraftId_CreatedAtUtc",
                table: "PublicationExports",
                columns: new[] { "OwnerId", "DraftId", "CreatedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PublicationExports");
        }
    }
}
