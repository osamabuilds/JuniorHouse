using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Romp.BuildingBlocks.Email;

/// <summary>
/// The Romp email shell and its parts (design system handoff <c>handoff/email</c>): one 600px column, tables for layout, every style inline, the
/// wordmark as live text, ink on white, marigold only for the one main button, sale red never used here (no price drops are carried yet). The only
/// <c>&lt;style&gt;</c> block is the phone media query, which a client that drops it simply ignores. Every value is HTML-encoded here (CHN-9, OCF-7).
/// </summary>
public static partial class BrandedEmail
{
    private const string Font = "'Manrope', 'Segoe UI', Arial, sans-serif";
    private const string Ink = "#111111";
    private const string Muted = "#5f5f5f";
    private const string Line = "#e5e5e5";
    private const string Marigold = "#d9a62e";

    /// <summary>The full document around <paramref name="bodyHtml"/>. <paramref name="preheader"/> is the hidden preview line clients show beside the subject.</summary>
    public static string Document(string title, string preheader, string bodyHtml)
    {
        var sb = new StringBuilder(2048 + bodyHtml.Length);
        sb.Append("<!doctype html>\n<html lang=\"en\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">")
            .Append("<meta name=\"x-apple-disable-message-reformatting\"><meta name=\"color-scheme\" content=\"light\"><title>").Append(Enc(title)).Append("</title>\n")
            .Append("<style>@media (max-width:620px){.wrap{width:100%!important}.pad{padding-left:20px!important;padding-right:20px!important}}</style></head>\n")
            .Append("<body style=\"margin:0;padding:0;background:#f5f5f5\">\n")
            .Append("<div style=\"display:none;max-height:0;overflow:hidden;opacity:0;color:transparent\">").Append(Enc(preheader)).Append("</div>\n")
            .Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"background:#f5f5f5\"><tr><td align=\"center\" style=\"padding:24px 12px\">\n")
            .Append("<table role=\"presentation\" class=\"wrap\" width=\"600\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"width:600px;max-width:600px;background:#ffffff\">\n")
            .Append("<tr><td class=\"pad\" align=\"center\" style=\"padding:28px 40px 22px;border-bottom:1px solid ").Append(Line).Append("\"><span style=\"font-family:").Append(Font)
            .Append(";font-size:30px;line-height:32px;font-weight:500;letter-spacing:-1px;color:").Append(Ink).Append("\">romp<span style=\"color:").Append(Marigold).Append("\">.</span></span></td></tr>\n")
            .Append("<tr><td class=\"pad\" style=\"padding:36px 40px 32px\">").Append(Style(bodyHtml)).Append("</td></tr>\n")
            .Append("<tr><td class=\"pad\" style=\"padding:20px 40px 28px;border-top:1px solid ").Append(Line).Append("\"><p style=\"margin:0;font-family:").Append(Font)
            .Append(";font-size:12px;line-height:18px;color:").Append(Muted).Append("\">You are getting this email because of an order or account at Romp.</p></td></tr>\n")
            .Append("</table></td></tr></table></body></html>");
        return sb.ToString();
    }

    public static string Eyebrow(string text) =>
        $"<p style=\"margin:0 0 8px;font-family:{Font};font-size:11px;line-height:16px;letter-spacing:2px;text-transform:uppercase;color:{Muted};font-weight:600\">{Enc(text)}</p>";

    public static string Heading(string text) =>
        $"<h1 style=\"margin:0 0 14px;font-family:{Font};font-size:26px;line-height:32px;font-weight:600;letter-spacing:-0.4px;color:{Ink}\">{Enc(text)}</h1>";

    public static string Paragraph(string text) =>
        $"<p style=\"margin:0 0 16px;font-family:{Font};font-size:15px;line-height:23px;color:{Ink};font-weight:400\">{Enc(text)}</p>";

    public static string SectionTitle(string text) =>
        $"<h2 style=\"margin:0 0 10px;font-family:{Font};font-size:13px;line-height:18px;font-weight:700;letter-spacing:1.2px;text-transform:uppercase;color:{Ink}\">{Enc(text)}</h2>";

    /// <summary>The one main button, in marigold. The address is only used when it is an absolute http or https address.</summary>
    public static string Button(string label, string? url) =>
        !IsAbsoluteWebAddress(url)
            ? string.Empty
            : $"<table role=\"presentation\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"margin:8px 0 24px\"><tr><td align=\"center\" bgcolor=\"{Marigold}\" style=\"border:1px solid {Marigold};border-radius:2px\">" +
              $"<a href=\"{Enc(url!)}\" style=\"display:inline-block;padding:15px 28px;font-family:{Font};font-size:14px;font-weight:700;letter-spacing:1.4px;text-transform:uppercase;color:{Ink};text-decoration:none\">{Enc(label)}</a></td></tr></table>";

    /// <summary>A quiet text link (the second action).</summary>
    public static string TextLink(string label, string? url) =>
        !IsAbsoluteWebAddress(url)
            ? string.Empty
            : $"<p style=\"margin:0 0 16px;font-family:{Font};font-size:14px;line-height:22px\"><a href=\"{Enc(url!)}\" style=\"color:{Ink};text-decoration:underline\">{Enc(label)}</a></p>";

    /// <summary>
    /// Gives the bare tags of a template body the brand's inline styles, so a database template written as plain paragraphs still looks like the
    /// design. A tag that already carries a <c>style</c> is left alone; values are encoded before this runs, so they cannot add a tag.
    /// </summary>
    public static string Style(string html)
    {
        html = BareParagraph().Replace(html, $"<p style=\"margin:0 0 16px;font-family:{Font};font-size:15px;line-height:23px;color:{Ink}\">");
        html = BareHeading().Replace(html, m => $"<{m.Groups[1].Value} style=\"margin:0 0 14px;font-family:{Font};font-size:20px;line-height:28px;font-weight:600;color:{Ink}\">");
        html = BareLink().Replace(html, m => $"<a href=\"{m.Groups[1].Value}\" style=\"color:{Ink};text-decoration:underline\">");
        html = BareList().Replace(html, m => $"<{m.Groups[1].Value} style=\"margin:0 0 16px;padding-left:20px;font-family:{Font};font-size:15px;line-height:23px;color:{Ink}\">");
        return html;
    }

    public static bool IsAbsoluteWebAddress(string? url) =>
        !string.IsNullOrWhiteSpace(url) && Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https";

    public static string Enc(string value) => WebUtility.HtmlEncode(value);

    private static string Clean(string value) => new(value.Where(c => !char.IsControl(c)).ToArray());

    [GeneratedRegex("<p>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BareParagraph();

    [GeneratedRegex("<(h[1-3])>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BareHeading();

    [GeneratedRegex("<a href=\"([^\"]*)\">", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BareLink();

    [GeneratedRegex("<(ul|ol)>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BareList();
}
