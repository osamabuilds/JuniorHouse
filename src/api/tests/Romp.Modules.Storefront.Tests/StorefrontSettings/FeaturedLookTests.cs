using System.Text.Json.Nodes;
using Romp.Modules.Storefront.Application.Navigation;
using Romp.Modules.Storefront.Application.PublishedCatalog;
using Romp.Modules.Storefront.Application.StorefrontSettings;
using Romp.Modules.Storefront.Domain.StorefrontSettings;
using Romp.Modules.Storefront.Tests.Support;
using Romp.Modules.Warehouse.Contracts;
using static Romp.Modules.Storefront.Tests.StorefrontSettings.SettingsContentBuilder;

namespace Romp.Modules.Storefront.Tests.StorefrontSettings;

/// <summary>Shop the look (docs/specs/storefront/shop-the-look, LOOK-1..4): the setting, the published document and the resolving query.</summary>
[Collection(StorefrontPostgresFixtureDefinition.Name)]
public sealed class FeaturedLookTests(StorefrontPostgres postgres)
{
    [Theory]
    [Trait("Spec", "LOOK-1")]
    [InlineData("girls/dresses/floral")]
    [InlineData("/girls/dresses")]
    [InlineData("/Girls/Dresses/Floral")]
    [InlineData("/girls/dresses/floral?x=1")]
    [InlineData("https://example.com/girls/dresses/floral")]
    public void Validate_ABadProductAddress_IsRefusedWithAnExample(string value)
    {
        var problems = SettingsValidator.Validate(Valid(items: [new SettingItem(SettingKey.FeaturedProduct, value)]));

        Assert.Contains(problems, p => p.Field == "settings.FeaturedProduct" && p.Message.Contains("/girls/dresses/floral-summer-dress"));
    }

    [Theory]
    [Trait("Spec", "LOOK-1")]
    [InlineData("")]
    [InlineData("/girls/dresses/floral-summer-dress")]
    public void Validate_EmptyOrAProductAddress_IsAccepted(string value) =>
        Assert.DoesNotContain(SettingsValidator.Validate(Valid(items: [new SettingItem(SettingKey.FeaturedProduct, value)])), p => p.Field == "settings.FeaturedProduct");

    [Theory]
    [Trait("Spec", "LOOK-2")]
    [InlineData("/girls/dresses/floral-1", true)]
    [InlineData("", false)]
    public void Build_PutsFeaturedPathInTheSettingsOnlyWhenSet(string value, bool present)
    {
        var settings = JsonNode.Parse(SiteDocumentBuilder.Build(Valid(items: [new SettingItem(SettingKey.FeaturedProduct, value)]), 1, [], includeDraftPages: false))!["settings"]!;

        Assert.Equal(present, settings["featured"] is not null);
        if (present)
        {
            Assert.Equal(value, settings["featured"]!["path"]!.GetValue<string>());
        }
    }

    private async Task<StorefrontHost> HostWithProductsAsync()
    {
        var host = await StorefrontHost.CreateAsync(postgres);
        host.Lookups.Genders.AddRange([new(1, "GIRLS", "Girls", 10, true)]);
        host.Lookups.Categories.AddRange([new(2, "DRESSES", "Dresses", 10, true)]);
        host.Lookups.Collections.AddRange([new(5, "SUMMER", "Summer", 10, true)]);
        host.Lookups.AgeBrackets.AddRange([new(3, "KIDS", "Kids 4-8Y", 10, true)]);
        host.Storage.Files["images/a.jpg"] = [1, 2, 3];
        host.Storage.Files["images/b.jpg"] = [1, 2, 3];
        await host.PublishAllPagesAsync();
        foreach (var id in new long[] { 1, 2 })
        {
            await host.SendAsync(new ApplyProductSnapshotCommand(id, Snapshots.Product(id: id)));
        }

        await host.SendAsync(new ApplyAvailabilityCommand(new StockAvailability(11, "SKU-1-1", 20, 1))); // product 1 can be bought; product 2 has no stock
        while (await host.SendAsync(new ProcessDerivativeCommand()) != DerivativeOutcome.NothingDue)
        {
        }

        return host;
    }

    private static async Task FeatureAsync(StorefrontHost host, string value)
    {
        var draft = await host.SendAsync(new GetDraftSettingsQuery());
        await host.SendAsync(new SaveContactSettingsCommand(draft.Version, [.. draft.Items.Where(i => i.Key != SettingKey.FeaturedProduct), new SettingItemDto(SettingKey.FeaturedProduct, value)], draft.PopularSearches));
        await host.SendAsync(new PublishSettingsCommand(await host.DraftVersionAsync(), "featured"));
        host.Cache.Invalidate();
    }

    [Fact]
    [Trait("Spec", "LOOK-3")]
    [Trait("Spec", "LOOK-4")]
    public async Task FeaturedLook_IsTheTileOfThePublishedBuyableProduct()
    {
        using var host = await HostWithProductsAsync();
        await FeatureAsync(host, "/girls/dresses/floral-1");

        var tile = await host.SendAsync(new GetFeaturedLookQuery());

        Assert.NotNull(tile);
        Assert.Equal("/girls/dresses/floral-1", tile.Path);
        Assert.Equal("Floral dress", tile.Name);
        Assert.Equal(1299m, tile.Price);
        Assert.NotEmpty(tile.Sizes);
    }

    [Fact]
    [Trait("Spec", "LOOK-3")]
    public async Task FeaturedLook_IsNothing_WhenNothingIsSet_TheProductHasNoStock_OrTheAddressIsUnknown()
    {
        using var host = await HostWithProductsAsync();
        Assert.Null(await host.SendAsync(new GetFeaturedLookQuery())); // nothing published yet

        await FeatureAsync(host, "/girls/dresses/floral-2"); // listed but nothing in stock
        Assert.Null(await host.SendAsync(new GetFeaturedLookQuery()));

        await FeatureAsync(host, "/girls/dresses/no-such-dress");
        Assert.Null(await host.SendAsync(new GetFeaturedLookQuery()));

        await FeatureAsync(host, string.Empty);
        Assert.Null(await host.SendAsync(new GetFeaturedLookQuery()));
    }
}
