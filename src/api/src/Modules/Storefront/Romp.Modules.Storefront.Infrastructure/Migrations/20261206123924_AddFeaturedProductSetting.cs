using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Romp.Modules.Storefront.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFeaturedProductSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "STFR",
                table: "STNG_KEY_LKP",
                columns: new[] { "ID", "CODE", "DSCR", "ACT_IND", "NAME", "SORT_SEQ" },
                values: new object[] { (short)9, "FEATURED_PRODUCT", "The product address for Shop the look, for example /girls/dresses/floral-summer-dress; empty hides the card", true, "Featured product", (short)9 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "STFR",
                table: "STNG_KEY_LKP",
                keyColumn: "ID",
                keyValue: (short)9);
        }
    }
}
