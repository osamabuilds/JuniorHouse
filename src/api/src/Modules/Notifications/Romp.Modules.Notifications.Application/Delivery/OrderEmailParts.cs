using System.Globalization;
using System.Text;
using Romp.BuildingBlocks.Email;
using Romp.Modules.Orders.Contracts;

namespace Romp.Modules.Notifications.Application.Delivery;

/// <summary>The order-specific parts of an order email: the item table (with the picture saved at order time) and the total row.</summary>
public static class OrderEmailParts
{
    private const string Font = "'Manrope', 'Segoe UI', Arial, sans-serif";
    private const string Ink = "#111111";
    private const string Muted = "#5f5f5f";
    private const string Line = "#e5e5e5";

    /// <summary>
    /// The order lines as the design's item table: a picture (when the line has one), the name, "Colour · Size · Qty n" and the line total. A line
    /// with no picture is text only, with no broken image (OLI-4); the picture is the JPEG saved at order time, 80px wide, with alt text (OLI-3).
    /// Every value is encoded (OLI-5).
    /// </summary>
    public static string Items(IEnumerable<OrderNotificationLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var sb = new StringBuilder($"<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"border-top:1px solid {Line};border-bottom:1px solid {Line};margin:0 0 16px\">");
        foreach (var line in lines)
        {
            var hasPicture = BrandedEmail.IsAbsoluteWebAddress(line.ImageUrl);
            sb.Append("<tr>");
            if (hasPicture)
            {
                var alt = string.IsNullOrWhiteSpace(line.ImageAlt) ? $"{Clean(line.Name)} in {Clean(line.Colour)}" : Clean(line.ImageAlt);
                sb.Append("<td width=\"80\" style=\"padding:12px 0;vertical-align:top\"><img src=\"").Append(BrandedEmail.Enc(line.ImageUrl!)).Append("\" width=\"80\" alt=\"")
                    .Append(BrandedEmail.Enc(alt)).Append("\" style=\"display:block;width:80px;height:auto;border:0;border-radius:2px\"></td>");
            }

            sb.Append("<td style=\"padding:12px 14px 12px ").Append(hasPicture ? "14px" : "0").Append(";vertical-align:top;font-family:").Append(Font)
                .Append(";font-size:14px;line-height:20px;color:").Append(Ink).Append("\">").Append(BrandedEmail.Enc(Clean(line.Name)))
                .Append("<br><span style=\"color:").Append(Muted).Append(";font-size:13px\">").Append(BrandedEmail.Enc(Clean(line.Colour))).Append(" · ")
                .Append(BrandedEmail.Enc(Clean(line.Size))).Append(" · Qty ").Append(line.Quantity.ToString(CultureInfo.InvariantCulture)).Append("</span></td>")
                .Append("<td align=\"right\" style=\"padding:12px 0;vertical-align:top;font-family:").Append(Font).Append(";font-size:14px;line-height:20px;white-space:nowrap;font-weight:600\">")
                .Append(BrandedEmail.Enc(Money(line.LineTotal))).Append("</td></tr>");
        }

        return sb.Append("</table>").ToString();
    }

    public static string TotalRow(string label, decimal total) =>
        $"<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"margin:0 0 24px\"><tr><td style=\"font-family:{Font};font-size:15px;line-height:22px;font-weight:700;color:{Ink}\">{BrandedEmail.Enc(label)}</td>" +
        $"<td align=\"right\" style=\"font-family:{Font};font-size:15px;line-height:22px;font-weight:700;color:{Ink}\">{BrandedEmail.Enc(Money(total))}</td></tr></table>";

    public static string Money(decimal amount) => string.Create(CultureInfo.InvariantCulture, $"PKR {amount:N2}");

    private static string Clean(string value) => new(value.Where(c => !char.IsControl(c)).ToArray());
}
