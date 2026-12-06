using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Romp.BuildingBlocks.Web;
using Romp.Modules.Cart.Contracts;
using Romp.Modules.Orders.Application.Orders;
using Romp.Modules.Orders.Domain.Orders;
using Romp.Modules.Orders.Infrastructure.Orders;
using Romp.Modules.Orders.Infrastructure.Persistence;
using Romp.Modules.Orders.Tests.Support;

namespace Romp.Modules.Orders.Tests.Orders;

/// <summary>
/// The picture of each order line (docs/specs/orders/order-line-images, OLI-1 to OLI-8): copied from what the bag showed when the order is placed,
/// kept as it was, shown to Notifications as an absolute JPEG address, and never able to stop an order.
/// </summary>
public sealed class OrderLinePictureTests(OrdersPostgres postgres) : IClassFixture<OrdersPostgres>
{
    private const string Site = "https://shop.example";

    private static string NewKey() => Guid.NewGuid().ToString("N");

    private static PlaceOrderCommand Place() =>
        new(NewKey(), new CheckoutContact("Ayesha Khan", "ayesha@example.com", "0300 1234567", true),
            new CheckoutAddress("Ayesha Khan", "0300 1234567", "House 4, Street 2", null, 2, 7, "54000", null), null, PaymentMethods.CashOnDelivery);

    private static CheckoutPricing WithPictures(string? webp, string? jpeg, string? alt)
    {
        var basket = FakePricing.Basket();
        return basket with
        {
            // The first line has a picture; the second has none, like a variant with no finished photo.
            Lines = [basket.Lines[0] with { ImageWebpUrl = webp, ImageJpegUrl = jpeg, ImageAlt = alt }, basket.Lines[1]],
        };
    }

    private static OrderNotificationQueries Queries(OrdrDbContext db, string? publicBaseUrl) =>
        new(db, new FakeCodLinks(), new FakeLookupLinks(), Options.Create(new SiteOptions { PublicBaseUrl = publicBaseUrl }), TimeProvider.System);

    private async Task<long> PlaceAsync(CheckoutPricing priced)
    {
        using var host = new OrdersHost(postgres);
        host.Pricing.Priced = priced;
        var result = await host.SendAsync(Place());
        await using var db = postgres.NewContext();
        return await db.Orders.Where(o => o.OrderNumber == result.OrderNumber).Select(o => o.Id).SingleAsync();
    }

    [Fact]
    [Trait("Spec", "OLI-1")]
    public async Task APlacedOrder_KeepsThePictureTheBagShowed_OnTheLineThatHadOne()
    {
        var id = await PlaceAsync(WithPictures("/media/p/1/320.webp", "/media/p/1/320.jpg", "Red dress, front"));

        await using var db = postgres.NewContext();
        var lines = await db.OrderLines.Where(l => l.OrderId == id).OrderBy(l => l.VariantId).ToListAsync();
        Assert.Equal(("/media/p/1/320.webp", "/media/p/1/320.jpg", "Red dress, front"), (lines[0].ImageWebpUrl, lines[0].ImageJpegUrl, lines[0].ImageAlt));
        Assert.Equal((null, null, null), (lines[1].ImageWebpUrl, lines[1].ImageJpegUrl, lines[1].ImageAlt));
    }

    [Fact]
    [Trait("Spec", "OLI-2")]
    [Trait("Spec", "OLI-3")]
    public async Task TheNotificationView_ShowsTheSavedJpeg_AsAnAbsoluteAddress_AndNeverTheWebp()
    {
        var id = await PlaceAsync(WithPictures("/media/p/1/320.webp", "/media/p/1/320.jpg", "Red dress, front"));

        // The catalogue picture changing later makes no difference: the order reads its own copy, whenever the email is sent or re-sent.
        await using var db = postgres.NewContext();
        var view = await Queries(db, Site).FindAsync(id, CancellationToken.None);

        var first = view!.Lines.OrderBy(l => l.Name).First();
        Assert.Equal("https://shop.example/media/p/1/320.jpg", first.ImageUrl);
        Assert.Equal("Red dress, front", first.ImageAlt);
        Assert.DoesNotContain(view.Lines, l => l.ImageUrl is not null && l.ImageUrl.EndsWith(".webp", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Spec", "OLI-4")]
    [Trait("Spec", "OLI-7")]
    public async Task ALineWithNoPicture_AndAnOrderPlacedBeforeThisChange_HaveNoAddress_AndNoError()
    {
        var id = await PlaceAsync(WithPictures(null, null, null));

        await using var db = postgres.NewContext();
        var view = await Queries(db, Site).FindAsync(id, CancellationToken.None);

        Assert.All(view!.Lines, l => Assert.Null(l.ImageUrl));
    }

    [Fact]
    [Trait("Spec", "OLI-6")]
    public async Task WithoutAPublicSiteAddress_ARelativePicturePathIsNotOffered_ButAnAbsoluteOneIs()
    {
        var relative = await PlaceAsync(WithPictures("/media/a.webp", "/media/a.jpg", "A"));
        var absolute = await PlaceAsync(WithPictures("https://cdn.example/a.webp", "https://cdn.example/a.jpg", "A"));

        await using var db = postgres.NewContext();
        var q = Queries(db, null);
        Assert.All((await q.FindAsync(relative, CancellationToken.None))!.Lines, l => Assert.Null(l.ImageUrl));
        Assert.Contains((await q.FindAsync(absolute, CancellationToken.None))!.Lines, l => l.ImageUrl == "https://cdn.example/a.jpg");
    }

    [Fact]
    [Trait("Spec", "OLI-6")]
    public async Task ASavedAddressThatIsNotHttp_IsNeverOffered()
    {
        var id = await PlaceAsync(WithPictures("javascript:alert(1)", "javascript:alert(1)", "A"));

        await using var db = postgres.NewContext();
        Assert.All((await Queries(db, Site).FindAsync(id, CancellationToken.None))!.Lines, l => Assert.Null(l.ImageUrl));
    }

    [Fact]
    [Trait("Spec", "OLI-8")]
    public async Task APictureThatDoesNotFitTheColumn_NeverStopsTheOrder()
    {
        var tooLong = "/media/" + new string('x', 600) + ".jpg";
        var id = await PlaceAsync(WithPictures(tooLong, tooLong, new string('a', 900)));

        await using var db = postgres.NewContext();
        var line = await db.OrderLines.Where(l => l.OrderId == id).OrderBy(l => l.VariantId).FirstAsync();
        Assert.Null(line.ImageWebpUrl);
        Assert.Null(line.ImageJpegUrl);
        Assert.Equal(OrderLine.MaxAltLength, line.ImageAlt!.Length);
    }
}
