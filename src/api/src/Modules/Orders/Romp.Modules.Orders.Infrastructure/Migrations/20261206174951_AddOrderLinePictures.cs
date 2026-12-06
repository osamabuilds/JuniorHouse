using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Romp.Modules.Orders.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderLinePictures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IMG_ALT",
                schema: "ORDR",
                table: "ORDR_LINE",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IMG_JPEG_URL",
                schema: "ORDR",
                table: "ORDR_LINE",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IMG_WEBP_URL",
                schema: "ORDR",
                table: "ORDR_LINE",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IMG_ALT",
                schema: "ORDR",
                table: "ORDR_LINE");

            migrationBuilder.DropColumn(
                name: "IMG_JPEG_URL",
                schema: "ORDR",
                table: "ORDR_LINE");

            migrationBuilder.DropColumn(
                name: "IMG_WEBP_URL",
                schema: "ORDR",
                table: "ORDR_LINE");
        }
    }
}
