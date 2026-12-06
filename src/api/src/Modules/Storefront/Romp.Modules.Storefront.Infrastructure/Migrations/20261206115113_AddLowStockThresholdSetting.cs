using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Romp.Modules.Storefront.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLowStockThresholdSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "STFR",
                table: "STNG_KEY_LKP",
                columns: new[] { "ID", "CODE", "DSCR", "ACT_IND", "NAME", "SORT_SEQ" },
                values: new object[] { (short)8, "LOW_STOCK_THRESHOLD", "Whole units, 0 to 100; empty uses the shop default", true, "Low-stock threshold", (short)8 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "STFR",
                table: "STNG_KEY_LKP",
                keyColumn: "ID",
                keyValue: (short)8);
        }
    }
}
