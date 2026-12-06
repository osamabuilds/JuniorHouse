using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Romp.Modules.Storefront.Application.StorefrontSettings;
using Romp.Modules.Storefront.Domain.StorefrontSettings;
using Romp.Modules.Storefront.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using static Romp.Modules.Storefront.Tests.StorefrontSettings.SettingsContentBuilder;

namespace Romp.Modules.Storefront.Tests.StorefrontSettings;

/// <summary>The hero eyebrow setting (docs/specs/storefront/hero-eyebrow, HERO-1..5): the small line above the home hero heading is a setting.</summary>
public sealed class HeroEyebrowTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    [Fact]
    [Trait("Spec", "HERO-2")]
    public void Validate_ALineOverSixtyCharacters_IsRejectedNamingTheField()
    {
        var problems = SettingsValidator.Validate(Valid(items: [new SettingItem(SettingKey.HeroEyebrow, new string('x', SettingsLimits.MaxHeroEyebrowLength + 1))]));

        Assert.Contains(problems, p => p.Field == "settings.HeroEyebrow" && p.Message.Contains("60 characters"));
    }

    [Theory]
    [Trait("Spec", "HERO-1")]
    [InlineData("")]
    [InlineData("Winter 2026 · Ages 1 to 8")]
    [InlineData("Eid collection")]
    public void Validate_EmptyOrUpToSixtyCharacters_IsAccepted(string value) =>
        Assert.DoesNotContain(SettingsValidator.Validate(Valid(items: [new SettingItem(SettingKey.HeroEyebrow, value)])), p => p.Field == "settings.HeroEyebrow");

    [Fact]
    [Trait("Spec", "HERO-2")]
    public void Build_WithALine_PutsItInTheSettingsDocument()
    {
        var content = Valid(items: [new SettingItem(SettingKey.HeroEyebrow, "Eid collection")]);

        var settings = JsonNode.Parse(SiteDocumentBuilder.Build(content, 1, [], includeDraftPages: false))!["settings"]!;

        Assert.Equal("Eid collection", settings["hero"]!["eyebrow"]!.GetValue<string>());
    }

    [Theory]
    [Trait("Spec", "HERO-3")]
    [InlineData("")]
    [InlineData(null)]
    public void Build_WithoutALine_HasNoHeroSection_SoTheStorefrontHidesIt(string? value)
    {
        SettingItem[] items = value is null ? [] : [new SettingItem(SettingKey.HeroEyebrow, value)];

        var settings = JsonNode.Parse(SiteDocumentBuilder.Build(Valid(items: items), 1, [], includeDraftPages: false))!["settings"]!;

        Assert.Null(settings["hero"]);
    }

    [Fact]
    [Trait("Spec", "HERO-4")]
    public async Task TheMigration_StartsTheSettingWithTheWordsTheHeroAlwaysHad_AndMovesTheDraftVersionOn()
    {
        await using var context = new StfrDbContext(new DbContextOptionsBuilder<StfrDbContext>()
            .UseNpgsql(_postgres.GetConnectionString(), npgsql => npgsql.MigrationsHistoryTable("MIG_HIST", "STFR")).Options);
        await context.Database.MigrateAsync("20261206123924_AddFeaturedProductSetting");
        var versionBefore = await context.Database.SqlQueryRaw<int>("""SELECT "VER_NO"::int AS "Value" FROM "STFR"."DRFT_MAIN" """).SingleAsync();

        await context.Database.MigrateAsync();

        var items = await context.SettingItems.ToListAsync();
        Assert.Equal("Winter 2026 · Ages 1 to 8", items.Single(i => i.Key == SettingKey.HeroEyebrow).Value);
        Assert.True(await context.Database.SqlQueryRaw<int>("""SELECT "VER_NO"::int AS "Value" FROM "STFR"."DRFT_MAIN" """).SingleAsync() > versionBefore);
    }
}
