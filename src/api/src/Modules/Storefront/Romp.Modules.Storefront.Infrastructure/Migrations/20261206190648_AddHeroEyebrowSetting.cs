using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Romp.Modules.Storefront.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHeroEyebrowSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "STFR",
                table: "STNG_KEY_LKP",
                columns: new[] { "ID", "CODE", "DSCR", "ACT_IND", "NAME", "SORT_SEQ" },
                values: new object[] { (short)10, "HERO_EYEBROW", "The small line above the home hero heading, for example Winter 2026 · Ages 1 to 8; empty hides it", true, "Hero eyebrow", (short)10 });

            // The home hero used to carry this line in its template. The setting starts with the same words, so the page does not change until the owner
            // edits it; an owner who already has a value for it keeps theirs. The settings version moves on so the admin shows a change to publish.
            migrationBuilder.Sql("""
                INSERT INTO "STFR"."STNG_ITEM" ("ID","STNG_KEY_ID","VAL","INSR_DTE","INSR_BY")
                SELECT COALESCE(MAX("ID"), 0) + 1, 10, 'Winter 2026 · Ages 1 to 8', now(), 'migration' FROM "STFR"."STNG_ITEM"
                WHERE NOT EXISTS (SELECT 1 FROM "STFR"."STNG_ITEM" WHERE "STNG_KEY_ID" = 10);
                UPDATE "STFR"."DRFT_MAIN" SET "VER_NO" = "VER_NO" + 1, "UPDT_DTE" = now(), "UPDT_BY" = 'migration';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""DELETE FROM "STFR"."STNG_ITEM" WHERE "STNG_KEY_ID" = 10;""");
            migrationBuilder.DeleteData(
                schema: "STFR",
                table: "STNG_KEY_LKP",
                keyColumn: "ID",
                keyValue: (short)10);
        }
    }
}
