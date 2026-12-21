using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintMindAI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddImageEdits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Recipe",
                table: "ImageVersions",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ImageVersions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CoverVersionId",
                table: "ImageAssets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastEditId",
                table: "ImageAssets",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Recipe",
                table: "ImageVersions");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ImageVersions");

            migrationBuilder.DropColumn(
                name: "CoverVersionId",
                table: "ImageAssets");

            migrationBuilder.DropColumn(
                name: "LastEditId",
                table: "ImageAssets");
        }
    }
}
