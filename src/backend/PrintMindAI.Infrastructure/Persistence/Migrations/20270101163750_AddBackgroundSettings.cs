using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintMindAI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBackgroundSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Background",
                table: "ImageVersions",
                type: "jsonb",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Background",
                table: "ImageVersions");
        }
    }
}
