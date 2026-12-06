using System.Text.Json.Nodes;
using Microsoft.Extensions.Options;
using Romp.Modules.Storefront.Application.StorefrontSettings;
using Romp.Modules.Storefront.Domain.StorefrontSettings;
using Romp.Modules.Storefront.Infrastructure;
using Romp.Modules.Storefront.Infrastructure.StorefrontSettings;
using static Romp.Modules.Storefront.Tests.StorefrontSettings.SettingsContentBuilder;

namespace Romp.Modules.Storefront.Tests.StorefrontSettings;

/// <summary>The low-stock threshold setting (docs/specs/storefront/low-stock-threshold, LST-S1..S7).</summary>
public sealed class LowStockThresholdTests
{
    private static PublishedLowStock Holder(int configured = 5) =>
        new(Options.Create(new StorefrontOptions { LowStockThreshold = configured }));

    [Theory]
    [Trait("Spec", "LST-S2")]
    [InlineData("-1")]
    [InlineData("101")]
    [InlineData("five")]
    [InlineData("2.5")]
    [InlineData("1e1")]
    public void Validate_ABadThreshold_IsRejectedNamingTheField(string value)
    {
        var problems = SettingsValidator.Validate(Valid(items: [new SettingItem(SettingKey.LowStockThreshold, value)]));

        Assert.Contains(problems, p => p.Field == "settings.LowStockThreshold" && p.Message.Contains("0 to 100"));
    }

    [Theory]
    [Trait("Spec", "LST-S1")]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("5")]
    [InlineData("100")]
    public void Validate_EmptyOrAWholeNumberInRange_IsAccepted(string value) =>
        Assert.DoesNotContain(SettingsValidator.Validate(Valid(items: [new SettingItem(SettingKey.LowStockThreshold, value)])), p => p.Field == "settings.LowStockThreshold");

    [Fact]
    [Trait("Spec", "LST-S6")]
    public void Build_WithAThreshold_PutsItInTheSettingsDocument()
    {
        var content = Valid(items: [new SettingItem(SettingKey.LowStockThreshold, "3")]);

        var settings = JsonNode.Parse(SiteDocumentBuilder.Build(content, 1, [], includeDraftPages: false))!["settings"]!;

        Assert.Equal(3, settings["stock"]!["lowThreshold"]!.GetValue<int>());
    }

    [Theory]
    [Trait("Spec", "LST-S6")]
    [InlineData("")]
    [InlineData(null)]
    public void Build_WithoutAThreshold_HasNoStockSection(string? value)
    {
        SettingItem[] items = value is null ? [] : [new SettingItem(SettingKey.LowStockThreshold, value)];

        var settings = JsonNode.Parse(SiteDocumentBuilder.Build(Valid(items: items), 1, [], includeDraftPages: false))!["settings"]!;

        Assert.Null(settings["stock"]);
    }

    [Fact]
    [Trait("Spec", "LST-S5")]
    public void Threshold_BeforeAnythingIsPublished_IsTheConfiguredDefault() => Assert.Equal(5, Holder().Threshold);

    [Fact]
    [Trait("Spec", "LST-S5")]
    public void Apply_ADocumentWithoutTheValue_KeepsTheConfiguredDefault()
    {
        var holder = Holder(7);
        holder.Apply("""{"brand":{"name":"Romp"}}""");

        Assert.Equal(7, holder.Threshold);
    }

    [Theory]
    [Trait("Spec", "LST-S4")]
    [InlineData("""{"stock":{"lowThreshold":2}}""", 2)]
    [InlineData("""{"stock":{"lowThreshold":0}}""", 0)]
    public void Apply_APublishedValue_ReplacesTheDefault(string json, int expected)
    {
        var holder = Holder();
        holder.Apply(json);

        Assert.Equal(expected, holder.Threshold);
    }

    [Fact]
    [Trait("Spec", "LST-S7")]
    public void Apply_ANewPublishWithoutTheValue_GoesBackToTheDefault()
    {
        var holder = Holder();
        holder.Apply("""{"stock":{"lowThreshold":2}}""");
        holder.Apply(null);

        Assert.Equal(5, holder.Threshold);
    }

    [Theory]
    [Trait("Spec", "LST-S5")]
    [InlineData("""{"stock":{"lowThreshold":"x"}}""")]
    [InlineData("""{"stock":{"lowThreshold":-3}}""")]
    [InlineData("""{"stock":{}}""")]
    public void Apply_ANonsenseValue_IsIgnored(string json)
    {
        var holder = Holder();
        holder.Apply(json);

        Assert.Equal(5, holder.Threshold);
    }
}
