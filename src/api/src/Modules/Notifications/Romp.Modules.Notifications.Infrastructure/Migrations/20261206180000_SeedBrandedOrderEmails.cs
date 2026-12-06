using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Romp.BuildingBlocks.Email;
using Romp.Modules.Notifications.Infrastructure.Persistence;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
#pragma warning disable CA1861 // migration: constant arrays are fine

namespace Romp.Modules.Notifications.Infrastructure.Migrations
{
    /// <summary>
    /// The three order emails in the Romp brand (design v10.5, handoff/email): an eyebrow with the order number, a heading, the sentences, the item
    /// table ({{Lines}}) and, for the cash on delivery request, the one marigold button. The plain-text bodies are the ones already in use; only the
    /// HTML changes. WhatsApp templates are approved by the provider with fixed placeholders, so they are not touched. The brand shell around the
    /// body is added when the message is rendered.
    /// </summary>
    [DbContext(typeof(NtfyDbContext))]
    [Migration("20261206180000_SeedBrandedOrderEmails")]
    public partial class SeedBrandedOrderEmails : Migration
    {
        private static readonly string[] Columns =
        [
            "NTFY_KIND_ID", "CHNL_ID", "LANG", "VER", "SUBJ", "TEXT_BODY", "HTML_BODY", "PRVD_TMPL_NAME", "ACT_IND", "INSR_DTE", "INSR_BY",
        ];

        private static readonly string[] ColumnTypes =
        [
            "smallint", "smallint", "character varying(5)", "smallint", "character varying(200)", "character varying(4000)",
            "character varying(20000)", "character varying(100)", "boolean", "timestamp with time zone", "character varying(100)",
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var at = new DateTimeOffset(2026, 12, 6, 0, 0, 0, TimeSpan.Zero);
            var eyebrow = BrandedEmail.Eyebrow("Order {{OrderNumber}}");
            const string Placeholder = "https://placeholder.invalid/";
            var confirmButton = BrandedEmail.Button("Confirm my order", Placeholder).Replace(Placeholder, "{{ConfirmLink}}", StringComparison.Ordinal);

            var confirmation = eyebrow + BrandedEmail.Heading("Thank you, {{CustomerName}}") + "<p>{{NextStep}}</p>{{Lines}}<p><strong>Total: {{Total}}</strong></p>"
                + "<p><a href=\"{{TrackLink}}\">Track your order</a></p>";
            var cancelled = eyebrow + BrandedEmail.Heading("Your order was cancelled")
                + "<p>Hi {{CustomerName}},</p><p>Your order {{OrderNumber}} has been cancelled because {{Reason}}.</p>";
            var codRequest = eyebrow + BrandedEmail.Heading("Please confirm your order")
                + "<p>Hi {{CustomerName}},</p><p>Please confirm your cash on delivery order {{OrderNumber}}.</p>{{Lines}}<p><strong>Total: {{Total}}</strong></p>" + confirmButton;

            migrationBuilder.InsertData(
                schema: "NTFY",
                table: "NTFY_TMPL",
                columns: Columns,
                columnTypes: ColumnTypes,
                values: new object[,]
                {
                    { (short)1, (short)1, "EN", (short)4, "Your Romp order {{OrderNumber}}",
                      "Hi {{CustomerName}},\n\nThank you for your order.\n\nOrder {{OrderNumber}}\n{{Lines}}\nTotal: {{Total}}\n\n{{NextStep}}\n\nTrack your order: {{TrackLink}}",
                      confirmation, null, true, at, "seed" },
                    { (short)2, (short)1, "EN", (short)3, "Your Romp order {{OrderNumber}} was cancelled",
                      "Hi {{CustomerName}},\n\nYour order {{OrderNumber}} has been cancelled because {{Reason}}.",
                      cancelled, null, true, at, "seed" },
                    { (short)3, (short)1, "EN", (short)3, "Please confirm your Romp order {{OrderNumber}}",
                      "Hi {{CustomerName}},\n\nPlease confirm your cash on delivery order {{OrderNumber}}.\n{{Lines}}\nTotal: {{Total}}\n\nConfirm my order: {{ConfirmLink}}",
                      codRequest, null, true, at, "seed" },
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""DELETE FROM "NTFY"."NTFY_TMPL" WHERE "CHNL_ID" = 1 AND "INSR_BY" = 'seed' AND (("NTFY_KIND_ID" = 1 AND "VER" = 4) OR ("NTFY_KIND_ID" IN (2, 3) AND "VER" = 3))""");
        }
    }
}
