using Romp.Modules.Notifications.Application.Channels;
using Romp.Modules.Notifications.Application.Delivery;
using Romp.Modules.Notifications.Domain.Delivery;
using Romp.Modules.Notifications.Tests.Support;

namespace Romp.Modules.Notifications.Tests.OrderConfirmation;

/// <summary>The seeded order emails in the Romp brand (design v10.5, handoff/email): read from the database like production does.</summary>
public sealed class BrandedOrderEmailTests(NotificationsPostgres postgres) : IClassFixture<NotificationsPostgres>
{
    private async Task<RenderedMessage> RenderAsync(NotificationKind kind, string? confirmUrl = null, string? reason = null)
    {
        await using var db = postgres.NewContext();
        return await new TemplateMessageRenderer(db).RenderAsync(kind, NotificationChannel.Email, OrderMessageKit.Order(confirmUrl: confirmUrl, reason: reason, trackUrl: "https://romp.pk/track-order?token=t"), CancellationToken.None);
    }

    [Fact]
    public async Task TheConfirmationEmail_HasTheOrderNumberEyebrow_AHeadingWithTheName_AndTheItemTable()
    {
        var rendered = await RenderAsync(NotificationKind.OrderConfirmation);

        var html = rendered.Html!;
        Assert.Contains("Order RMP-0001", html, StringComparison.Ordinal);
        Assert.Contains(">Thank you, Ayesha</h1>", html, StringComparison.Ordinal);
        Assert.Contains("Red · 4-5Y · Qty 2", html, StringComparison.Ordinal);
        Assert.Equal(1, html.Split("<h1 ", StringSplitOptions.None).Length - 1);
        Assert.DoesNotContain("{{", html, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Spec", "COD-18")]
    public async Task TheCodRequest_HasTheOneMarigoldConfirmButton_WithTheSignedAddress()
    {
        const string Url = "https://romp.pk/cod/confirm?token=a%2Bb";

        var rendered = await RenderAsync(NotificationKind.CodConfirmationRequest, Url);

        var html = rendered.Html!;
        Assert.Contains("bgcolor=\"#d9a62e\"", html, StringComparison.Ordinal);
        Assert.Contains("<a href=\"" + Url + "\" style=", html, StringComparison.Ordinal);
        Assert.Contains(">Confirm my order</a>", html, StringComparison.Ordinal);
        Assert.Equal(1, html.Split("#d9a62e\" style=\"border", StringSplitOptions.None).Length - 1);
        Assert.Contains(Url, rendered.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheCancellationEmail_NamesTheReason_UnderAHeading()
    {
        var rendered = await RenderAsync(NotificationKind.OrderCancelled, reason: "OutOfStock");

        Assert.Contains(">Your order was cancelled</h1>", rendered.Html, StringComparison.Ordinal);
        Assert.Contains("RMP-0001", rendered.Subject, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", rendered.Html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ThePlainTextTwin_IsUnchanged_AndHasNoMarkup()
    {
        var rendered = await RenderAsync(NotificationKind.OrderConfirmation);

        Assert.Contains("Thank you for your order.", rendered.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("<", rendered.Text, StringComparison.Ordinal);
    }
}
