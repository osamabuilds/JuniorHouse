using Romp.Modules.Catalog.Contracts;
using Romp.Modules.Reference.Contracts;
using Romp.Modules.Storefront.Application.Abstractions;
using Romp.Modules.Storefront.Application.Navigation;
using Romp.Modules.Storefront.Application.PublishedCatalog;
using Romp.Modules.Storefront.Domain;
using Romp.Modules.Storefront.Infrastructure;
using Romp.Modules.Storefront.Tests.Support;
using Romp.Modules.Warehouse.Contracts;

namespace Romp.Modules.Storefront.Tests.Navigation;

/// <summary>Category counts (docs/specs/storefront/category-counts, CAT-1..5) against a real PostgreSQL and lookup rows.</summary>
[Collection(StorefrontPostgresFixtureDefinition.Name)]
public sealed class CategoryCountsQueryTests(StorefrontPostgres postgres)
{
    private static async Task<StorefrontHost> HostAsync(StorefrontPostgres postgres)
    {
        var host = await StorefrontHost.CreateAsync(postgres);
        host.Lookups.Genders.AddRange([new(1, "GIRLS", "Girls", 10, true), new(2, "BOYS", "Boys", 20, true)]);
        host.Lookups.Categories.AddRange([new(1, "DRESSES", "Dresses", 10, true), new(2, "TOPS", "Tops", 20, true), new(3, "SHORTS", "Shorts", 30, true)]);
        host.Lookups.Collections.AddRange([new(1, "SUMMER", "Summer", 10, true)]);
        host.Lookups.AgeBrackets.AddRange([new(1, "KIDS", "Kids 4-8Y", 10, true)]);
        host.Storage.Files["images/a.jpg"] = [1, 2, 3];
        return host;
    }

    private static async Task ListableAsync(StorefrontHost host, long id, string gender, string category, bool stocked = true)
    {
        var snapshot = Snapshots.Product(id: id, variants: [Snapshots.Variant(10 * id + 1, $"SKU-{id}", price: 800m)], images: [Snapshots.Image(100 * id + 1, 1)]) with
        {
            Gender = new PublishedCode(1, gender, gender),
            Category = new PublishedCode(1, category, category),
        };
        await host.SendAsync(new ApplyProductSnapshotCommand(id, snapshot));
        if (stocked)
        {
            await host.SendAsync(new ApplyAvailabilityCommand(new StockAvailability(10 * id + 1, $"SKU-{id}", 20, 1)));
        }

        while (await host.SendAsync(new ProcessDerivativeCommand()) != DerivativeOutcome.NothingDue)
        {
        }
    }

    [Fact]
    [Trait("Spec", "CAT-1")]
    [Trait("Spec", "CAT-2")]
    public async Task EachCategoryWithListableProducts_IsCounted_AndOneWithNoneIsLeftOut()
    {
        using var host = await HostAsync(postgres);
        await ListableAsync(host, 1, "GIRLS", "DRESSES");
        await ListableAsync(host, 2, "GIRLS", "DRESSES");
        await ListableAsync(host, 3, "GIRLS", "TOPS", stocked: false); // nothing in stock: not counted, so no tile
        await ListableAsync(host, 4, "BOYS", "TOPS");

        var page = await host.SendAsync(new GetCategoryCountsQuery(null, 1, 25));

        Assert.Equal([("girls", "dresses", 2), ("boys", "tops", 1)], page.Items.Select(i => (i.GenderCode, i.CategoryCode, i.Count)).ToArray());
        var dresses = page.Items[0];
        Assert.Equal(("Girls", "Dresses", "/girls/dresses"), (dresses.GenderName, dresses.CategoryName, dresses.Path));
        Assert.NotNull(dresses.Image);
        Assert.Equal(2, page.TotalCount);
    }

    [Fact]
    [Trait("Spec", "CAT-3")]
    public async Task WithAnAudience_OnlyItsCategoriesComeBack()
    {
        using var host = await HostAsync(postgres);
        await ListableAsync(host, 1, "GIRLS", "DRESSES");
        await ListableAsync(host, 2, "BOYS", "SHORTS");

        var boys = await host.SendAsync(new GetCategoryCountsQuery("boys", 1, 25));

        Assert.Equal(["shorts"], boys.Items.Select(i => i.CategoryCode).ToArray());
    }

    [Fact]
    [Trait("Spec", "CAT-4")]
    public async Task ThePagesAreStable_AndThePageSizeIsClamped()
    {
        using var host = await HostAsync(postgres);
        await ListableAsync(host, 1, "GIRLS", "DRESSES");
        await ListableAsync(host, 2, "GIRLS", "TOPS");
        await ListableAsync(host, 3, "BOYS", "SHORTS");

        var first = await host.SendAsync(new GetCategoryCountsQuery(null, 1, 2));
        var second = await host.SendAsync(new GetCategoryCountsQuery(null, 2, 2));
        var clamped = await host.SendAsync(new GetCategoryCountsQuery(null, 1, 500));
        var tiny = await host.SendAsync(new GetCategoryCountsQuery(null, 1, 0));

        Assert.Equal(["dresses", "tops"], first.Items.Select(i => i.CategoryCode).ToArray());
        Assert.Equal(["shorts"], second.Items.Select(i => i.CategoryCode).ToArray());
        Assert.Equal((3, 2), (first.TotalCount, first.TotalPages));
        Assert.Equal(100, clamped.PageSize);
        Assert.Equal(1, tiny.PageSize);
    }
}
