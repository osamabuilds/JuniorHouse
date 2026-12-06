using Romp.BuildingBlocks.Email;
using Romp.Modules.Notifications.Application.Channels;
using Romp.Modules.Notifications.Application.Delivery;
using Romp.Modules.Notifications.Domain.Delivery;
using Romp.Modules.Orders.Contracts;

namespace Romp.Modules.Notifications.Tests.Channels;

/// <summary>
/// The order email's brand shell and the line pictures (docs/specs/orders/order-line-images OLI-3 to OLI-5; design v10.5 handoff/email): one
/// column, inline styles, a hidden preview line, the picture only in the HTML twin, and every value encoded.
/// </summary>
public sealed class OrderPictureEmailTests
{
    private static OrderNotificationView Order(params OrderNotificationLine[] lines) =>
        new(1, "RMP-0001", "COD", "Ayesha", "a@example.com", "+923001234567", true, 1500m, lines, CodConfirmUrl: "https://shop.example/cod/confirm?token=t", TrackUrl: "https://shop.example/track-order?token=t");

    private static MessageTemplate Template() =>
        new(NotificationKind.OrderConfirmation, NotificationChannel.Email, "EN", 1, "Order {{OrderNumber}}", "Hi {{CustomerName}} {{Lines}} {{Total}}", "<p>Hi {{CustomerName}}</p>{{Lines}}<p>{{Total}}</p>", null);

    private static OrderNotificationLine Line(string name = "Red Dress", string? image = "https://shop.example/media/p/1/320.jpg", string? alt = "Red dress, front") =>
        new(name, "Red", "4-5Y", 2, 1500m, image, alt);

    [Fact]
    [Trait("Spec", "OLI-3")]
    public void TheHtmlTwin_ShowsTheSavedPicture_WithAnAbsoluteSource_Width_AndAltText_AndTheTextTwinHasNone()
    {
        var rendered = TemplateEngine.Render(Template(), Order(Line()));

        Assert.Contains("<img src=\"https://shop.example/media/p/1/320.jpg\" width=\"80\" alt=\"Red dress, front\"", rendered.Html, StringComparison.Ordinal);
        Assert.DoesNotContain("320.jpg", rendered.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("<img", rendered.Text, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Spec", "OLI-3")]
    public void WhatsApp_CarriesNoPicture()
    {
        var whatsApp = new MessageTemplate(NotificationKind.OrderConfirmation, NotificationChannel.WhatsApp, "EN", 1, "Order {{OrderNumber}}", "Hi {{CustomerName}} {{Lines}}", null, "romp_order");

        var rendered = TemplateEngine.Render(whatsApp, Order(Line()));

        Assert.Null(rendered.Html);
        Assert.DoesNotContain("320.jpg", rendered.Text, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Spec", "OLI-4")]
    public void ALineWithNoPicture_IsTextOnly_WithNoImageTag()
    {
        var rendered = TemplateEngine.Render(Template(), Order(Line(image: null)));

        Assert.DoesNotContain("<img", rendered.Html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Red Dress", rendered.Html, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Spec", "OLI-3")]
    public void WithoutAltText_TheAltIsTheProductNameAndColour()
    {
        var rendered = TemplateEngine.Render(Template(), Order(Line(alt: null)));

        Assert.Contains("alt=\"Red Dress in Red\"", rendered.Html, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Spec", "OLI-5")]
    public void HostileNamesAndAltText_AreEncoded_AndAPictureAddressCannotBreakOutOfTheAttribute()
    {
        var hostile = Line("<script>alert(1)</script>", "https://shop.example/a.jpg\" onerror=\"alert(1)", "\"><img src=x onerror=alert(1)>");

        var rendered = TemplateEngine.Render(Template(), Order(hostile));

        Assert.DoesNotContain("<script>", rendered.Html, StringComparison.Ordinal);
        Assert.DoesNotContain("onerror=\"alert", rendered.Html, StringComparison.Ordinal);
        Assert.DoesNotContain("<img src=x", rendered.Html, StringComparison.Ordinal);
        Assert.Contains("&lt;script&gt;", rendered.Html, StringComparison.Ordinal);
    }

    [Theory]
    [Trait("Spec", "OLI-6")]
    [InlineData("/media/p/1/320.jpg")]
    [InlineData("javascript:alert(1)")]
    [InlineData("data:image/png;base64,AAAA")]
    [InlineData("")]
    public void OnlyAnAbsoluteHttpAddress_IsEverUsedAsAPictureSource(string address)
    {
        var rendered = TemplateEngine.Render(Template(), Order(Line(image: address)));

        Assert.DoesNotContain("<img", rendered.Html, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Spec", "OLI-7")]
    public void TheFallbackRenderer_ShowsThePicture_Too_ForAnyKind()
    {
        foreach (var kind in new[] { NotificationKind.OrderConfirmation, NotificationKind.OrderCancelled, NotificationKind.CodConfirmationRequest })
        {
            var rendered = PlainMessageRenderer.RenderPlain(kind, NotificationChannel.Email, Order(Line()));

            Assert.Contains("<img src=\"https://shop.example/media/p/1/320.jpg\"", rendered.Html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void TheEmail_IsOneBrandedColumn_WithAHiddenPreviewLine_InlineStyles_AndTheWordmarkAsText()
    {
        var rendered = TemplateEngine.Render(Template(), Order(Line()));

        var html = rendered.Html!;
        Assert.StartsWith("<!doctype html>", html, StringComparison.Ordinal);
        Assert.Contains("width=\"600\"", html, StringComparison.Ordinal);
        Assert.Contains("display:none;max-height:0;overflow:hidden", html, StringComparison.Ordinal);
        Assert.Contains("romp<span", html, StringComparison.Ordinal);
        Assert.Contains("<style>@media (max-width:620px)", html, StringComparison.Ordinal);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(html, "<style"));
        Assert.Contains("<p style=\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<p>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void TheMainButton_IsMarigold_AndOnlyBuiltForAnAbsoluteAddress()
    {
        Assert.Contains("bgcolor=\"#d9a62e\"", BrandedEmail.Button("Confirm my order", "https://shop.example/c"), StringComparison.Ordinal);
        Assert.Equal(string.Empty, BrandedEmail.Button("Confirm my order", "javascript:alert(1)"));
        Assert.Equal(string.Empty, BrandedEmail.Button("Confirm my order", null));
    }

    [Fact]
    public void TheShippedFallback_HasTheTrackButton_AndTheDeliveryFailedFallbackToo()
    {
        foreach (var kind in new[] { NotificationKind.OrderShipped, NotificationKind.DeliveryAttemptFailed })
        {
            var rendered = PlainMessageRenderer.RenderPlain(kind, NotificationChannel.Email, Order(Line(image: null)));

            Assert.Contains(">Track your parcel</a>", rendered.Html, StringComparison.Ordinal);
            Assert.Contains("<h1 ", rendered.Html, StringComparison.Ordinal);
        }
    }
}
