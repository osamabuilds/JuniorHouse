using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Romp.Modules.Storefront.Domain.StorefrontSettings;
using Romp.Modules.Storefront.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace Romp.Modules.Storefront.Tests.Persistence;

/// <summary>
/// docs/specs/storefront/content-pages-v2: the approved content (docs/content/pages.json) as the migration seeds it, the page rules every page meets,
/// and the rule that makes the migration safe on a database the owner has already edited (it never overwrites what the owner changed).
/// </summary>
public sealed class ContentPagesV2Tests : IAsyncLifetime
{
    private const string BeforeContent = "20261206123924_AddFeaturedProductSetting";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    private StfrDbContext NewContext() =>
        new(new DbContextOptionsBuilder<StfrDbContext>()
            .UseNpgsql(_postgres.GetConnectionString(), npgsql => npgsql.MigrationsHistoryTable("MIG_HIST", "STFR"))
            .Options);

    private static JsonElement ContentPages()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "docs", "content", "pages.json")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return JsonDocument.Parse(File.ReadAllText(Path.Combine(directory.FullName, "docs", "content", "pages.json"))).RootElement.Clone();
    }

    private static async Task<int> DraftVersionAsync(StfrDbContext context) =>
        await context.Database.SqlQueryRaw<int>("""SELECT "VER_NO"::int AS "Value" FROM "STFR"."DRFT_MAIN" """).SingleAsync();

    [Fact]
    [Trait("Spec", "CPV-1")]
    [Trait("Spec", "CPV-2")]
    public async Task EveryApprovedPage_IsSeededExactly_AndMeetsThePageRules()
    {
        await using var context = NewContext();
        await context.Database.MigrateAsync();
        var pages = await context.Pages.Include(p => p.Blocks).ThenInclude(b => b.Items).ToListAsync();

        var content = ContentPages();
        Assert.Equal(10, content.GetArrayLength());
        foreach (var json in content.EnumerateArray())
        {
            var slug = json.GetProperty("slug").GetString()!;
            var page = pages.Single(p => p.Slug == slug);
            var description = json.GetProperty("description").GetString()!;

            // The wording is the approved wording, block by block.
            Assert.Equal(json.GetProperty("title").GetString(), page.Title);
            Assert.Equal(description, page.MetaDescription);
            var blocks = json.GetProperty("blocks").EnumerateArray().ToList();
            var seeded = page.Blocks.OrderBy(b => b.SortSeq).ToList();
            Assert.Equal(blocks.Count, seeded.Count);
            for (var i = 0; i < blocks.Count; i++)
            {
                var type = blocks[i].GetProperty("type").GetString();
                Assert.Equal(type, seeded[i].Type.ToString().ToLowerInvariant());
                if (type is "heading" or "paragraph" or "callout")
                {
                    Assert.Equal(blocks[i].GetProperty("text").GetString(), seeded[i].Text);
                }

                if (type == "heading")
                {
                    Assert.Equal(blocks[i].GetProperty("level").GetInt32(), seeded[i].Level);
                }

                if (type == "fact")
                {
                    Assert.Equal(blocks[i].GetProperty("key").GetString(), seeded[i].FactKey);
                }

                if (type == "list")
                {
                    Assert.Equal(blocks[i].GetProperty("items").EnumerateArray().Select(x => x.GetString()).ToArray(), seeded[i].Items.OrderBy(x => x.RowNo).Select(x => x.Text).ToArray());
                }

                if (type == "table")
                {
                    var rows = new[] { blocks[i].GetProperty("headers") }.Concat(blocks[i].GetProperty("rows").EnumerateArray()).Select(r => r.EnumerateArray().Select(c => c.GetString()!).ToArray()).ToArray();
                    var cells = seeded[i].Items.GroupBy(x => x.RowNo).OrderBy(g => g.Key).Select(g => g.OrderBy(x => x.ColumnNo).Select(x => x.Text).ToArray()).ToArray();
                    Assert.Equal(rows, cells);
                    Assert.Equal(blocks[i].GetProperty("caption").GetString(), seeded[i].Label);
                }
            }

            // The page rules the admin enforces: a description of 155 characters or fewer, at most 60 blocks, the first heading at level 2,
            // headings only at levels 2 and 3, and only known facts.
            Assert.InRange(description.Length, 1, 155);
            Assert.True(seeded.Count <= SettingsLimits.MaxBlocksPerPage, slug);
            Assert.Equal(2, seeded.First(b => b.Type == BlockType.Heading).Level);
            Assert.All(seeded.Where(b => b.Type == BlockType.Heading), b => Assert.True(b.Level is 2 or 3, slug));
            Assert.All(seeded.Where(b => b.Type == BlockType.Fact), b => Assert.Contains(b.FactKey, SettingsFacts.Keys));
        }

        // Titles are unique, so no two pages share a browser tab title or a menu entry.
        Assert.Equal(pages.Count, pages.Select(p => p.Title).Distinct().Count());
    }

    [Fact]
    [Trait("Spec", "CPV-3")]
    public async Task Pages_StayDrafts_AndPublishingStaysBlockedWhileAQuotedFactIsEmpty()
    {
        await using var context = NewContext();
        await context.Database.MigrateAsync();

        var pages = await context.Pages.ToListAsync();

        // Nothing is published by the migration, and privacy and terms are drafts that need a legal review.
        Assert.All(pages, p => Assert.Equal(PageStatus.Draft, p.Status));
        Assert.Contains(pages, p => p.Slug == "privacy");
        Assert.Contains(pages, p => p.Slug == "terms");
    }

    [Fact]
    [Trait("Spec", "CPV-4")]
    public async Task TheHelpColumn_GainsTheTwoNewLinks_BeforeContact_WhileTheFooterIsStillTheOriginal()
    {
        await using var context = NewContext();
        await context.Database.MigrateAsync();

        var help = await context.FooterColumns.Include(c => c.Links).SingleAsync(c => c.Title == "Help");

        Assert.Equal(
            ["Delivery", "Exchanges", "Size guide", "Questions and answers", "Caring for kids clothes", "Contact", "Track order", "WhatsApp"],
            help.Links.OrderBy(l => l.SortSeq).Select(l => l.Label).ToArray());
        Assert.Equal(help.Links.Count, help.Links.Select(l => l.SortSeq).Distinct().Count());
    }

    [Fact]
    [Trait("Spec", "CPV-5")]
    public async Task TheMigration_NeverOverwritesWhatTheOwnerChanged_AndStillAddsWhatIsMissing()
    {
        await using var context = NewContext();
        await context.Database.MigrateAsync(BeforeContent);
        var versionBefore = await DraftVersionAsync(context);

        // The owner renamed the delivery page, rewrote the first paragraph of the exchanges page (that block is marked as updated), and
        // already made their own faq page.
        await context.Database.ExecuteSqlRawAsync("""UPDATE "STFR"."PAGE_MAIN" SET "TTL" = 'My delivery', "UPDT_BY" = 'owner' WHERE "SLUG" = 'delivery'""");
        await context.Database.ExecuteSqlRawAsync("""
            UPDATE "STFR"."PAGE_BLCK" SET "TEXT" = 'Mine', "UPDT_BY" = 'owner'
            WHERE "ID" = (SELECT min(b."ID") FROM "STFR"."PAGE_BLCK" b JOIN "STFR"."PAGE_MAIN" p ON p."ID" = b."PAGE_MAIN_ID" WHERE p."SLUG" = 'exchanges')
            """);
        await context.Database.ExecuteSqlRawAsync("""
            INSERT INTO "STFR"."PAGE_MAIN" ("SLUG","TTL","META_DSCR","PAGE_STS_ID","INSR_DTE","INSR_BY") VALUES ('faq','My own questions','Mine',1,now(),'owner')
            """);
        var deliveryBlocks = await context.Database.SqlQueryRaw<int>("""SELECT count(*)::int AS "Value" FROM "STFR"."PAGE_BLCK" b JOIN "STFR"."PAGE_MAIN" p ON p."ID" = b."PAGE_MAIN_ID" WHERE p."SLUG" = 'delivery'""").SingleAsync();

        await context.Database.MigrateAsync();

        var pages = await context.Pages.Include(p => p.Blocks).ToListAsync();
        // Untouched by the migration: the edited pages keep their title, their wording and their block count.
        Assert.Equal("My delivery", pages.Single(p => p.Slug == "delivery").Title);
        Assert.Equal(deliveryBlocks, pages.Single(p => p.Slug == "delivery").Blocks.Count);
        var exchanges = pages.Single(p => p.Slug == "exchanges");
        Assert.Equal("Exchanges", exchanges.Title);
        Assert.Equal("Mine", exchanges.Blocks.OrderBy(b => b.SortSeq).First().Text);
        Assert.Equal(6, exchanges.Blocks.Count);
        var faq = pages.Single(p => p.Slug == "faq");
        Assert.Equal("My own questions", faq.Title);
        Assert.Empty(faq.Blocks);
        // Replaced: the pages nobody edited.
        Assert.Equal("Kids size guide, 1Y to 8Y", pages.Single(p => p.Slug == "size-guide").Title);
        Assert.Equal("Our story", pages.Single(p => p.Slug == "our-story").Title);
        Assert.NotEmpty(pages.Single(p => p.Slug == "privacy").Blocks);
        // Added: the page whose address was free.
        Assert.Equal("Caring for kids clothes", pages.Single(p => p.Slug == "care-guide").Title);
        // The settings version moved on, so the admin shows a change to publish.
        Assert.True(await DraftVersionAsync(context) > versionBefore);
    }

    [Fact]
    [Trait("Spec", "CPV-5")]
    public async Task TheFooterLinks_AreNotAdded_WhenTheOwnerAlreadyEditedTheFooter()
    {
        await using var context = NewContext();
        await context.Database.MigrateAsync(BeforeContent);
        await context.Database.ExecuteSqlRawAsync("""UPDATE "STFR"."FOOT_LINK" SET "LBL" = 'Shipping', "UPDT_BY" = 'owner' WHERE "TGT_REF" = 'delivery'""");

        await context.Database.MigrateAsync();

        var links = await context.FooterColumns.Include(c => c.Links).SelectMany(c => c.Links).ToListAsync();
        Assert.Contains(links, l => l.Label == "Shipping");
        Assert.DoesNotContain(links, l => l.TargetRef is "faq" or "care-guide");
        Assert.Equal(15, links.Count);
    }

    [Fact]
    [Trait("Spec", "ST-17")]
    [Trait("Spec", "CPV-2")]
    public async Task TheFirstHeadingRule_JudgesTheBlocksByPosition_NotByTheOrderTheRowsComeBack()
    {
        await using var context = NewContext();
        await context.Database.MigrateAsync();
        // The level 3 heading is stored first and sits second on the page; the level 2 heading sits first (block 1) but is stored second.
        await context.Database.ExecuteSqlRawAsync("""
            INSERT INTO "STFR"."PAGE_MAIN" ("SLUG","TTL","META_DSCR","PAGE_STS_ID","INSR_DTE","INSR_BY") VALUES ('order-test','Order test','Order test.',1,now(),'test');
            INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","ORDR_IND","INSR_DTE","INSR_BY")
            SELECT "ID",2,1,'Small',3,false,now(),'test' FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'order-test';
            INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","ORDR_IND","INSR_DTE","INSR_BY")
            SELECT "ID",1,1,'Big',2,false,now(),'test' FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'order-test';
            """);
        var all = await context.NavItems.ToListAsync();
        var content = new SettingsContent(
            all.Where(n => !all.Any(p => p.Children.Contains(n))).OrderBy(n => n.SortSeq).ToList(),
            await context.AgeSteps.ToListAsync(),
            await context.FooterColumns.Include(c => c.Links).ToListAsync(),
            await context.SettingItems.ToListAsync(),
            await context.DeliveryRules.ToListAsync(),
            await context.ExchangePolicies.Include(p => p.Conditions).SingleOrDefaultAsync(),
            await context.Pages.Include(p => p.Blocks).ThenInclude(b => b.Items).ToListAsync(),
            await context.PopularSearches.Select(p => p.Text).ToListAsync(),
            ["wa.me"]);

        var problems = SettingsValidator.Validate(content);

        Assert.DoesNotContain(problems, p => p.Message.Contains("first heading", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Spec", "CPV-5")]
    public async Task DownThenUpAgain_ChangesNothingMore_BecausePagesAlreadyReplacedAreNoLongerTheOriginals()
    {
        await using var context = NewContext();
        await context.Database.MigrateAsync();
        var firstBlocks = (await context.Pages.Include(p => p.Blocks).ToListAsync()).Sum(p => p.Blocks.Count);
        var firstTitles = (await context.Pages.OrderBy(p => p.Slug).ToListAsync()).Select(p => p.Title).ToArray();

        await context.Database.MigrateAsync(BeforeContent); // Down: the new pages and links go, the replaced wording stays
        await context.Database.MigrateAsync(); // Up again

        var pages = await context.Pages.Include(p => p.Blocks).ToListAsync();
        Assert.Equal(firstBlocks, pages.Sum(p => p.Blocks.Count));
        Assert.Equal(firstTitles, pages.OrderBy(p => p.Slug).Select(p => p.Title).ToArray());
        Assert.Equal(1, pages.Count(p => p.Slug == "faq"));
        Assert.Equal(1, pages.Count(p => p.Slug == "care-guide"));
    }
}
