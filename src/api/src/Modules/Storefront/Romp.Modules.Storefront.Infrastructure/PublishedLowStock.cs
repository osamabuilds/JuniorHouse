using System.Globalization;
using System.Text.Json.Nodes;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Romp.Modules.Storefront.Application.StorefrontSettings;

namespace Romp.Modules.Storefront.Infrastructure;

/// <summary>
/// The low-stock threshold the owner published (<c>stock.lowThreshold</c>, LST-S6), held in memory so the synchronous read paths can use it.
/// With nothing published the configured default applies (LST-S5). Loaded at start-up and refreshed after every publish (LST-S7).
/// </summary>
public sealed class PublishedLowStock(IOptions<StorefrontOptions> options)
{
    private volatile int published = -1;

    /// <summary>The published value, else <c>Storefront:LowStockThreshold</c>.</summary>
    public int Threshold => published >= 0 ? published : options.Value.LowStockThreshold;

    /// <summary>Reads the value out of a published settings document; absent or not a number means "use the default".</summary>
    public void Apply(string? settingsJson) => published = Parse(settingsJson);

    internal static int Parse(string? settingsJson)
    {
        if (string.IsNullOrWhiteSpace(settingsJson))
        {
            return -1;
        }

        var node = JsonNode.Parse(settingsJson)?["stock"]?["lowThreshold"];
        return node is not null && int.TryParse(node.ToJsonString(), NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : -1;
    }

    public async Task RefreshAsync(ISender sender, CancellationToken cancellationToken)
    {
        var current = await sender.Send(new GetPublishedSettingsQuery(), cancellationToken);
        Apply(current?.Json);
    }
}

/// <summary>Loads the published threshold once when the API starts, so a restart keeps the owner's value (LST-S7).</summary>
internal sealed partial class LowStockLoader(IServiceScopeFactory scopes, PublishedLowStock holder, ILogger<LowStockLoader> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await holder.RefreshAsync(scope.ServiceProvider.GetRequiredService<ISender>(), cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The database may not be migrated yet on a first start; the configured default applies until the next publish.
            LogLoadFailed(logger, ex);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    [LoggerMessage(Level = LogLevel.Warning, Message = "The published low-stock threshold could not be loaded; the configured default is used.")]
    private static partial void LogLoadFailed(ILogger logger, Exception exception);
}

/// <summary>Reads <c>featured.path</c> out of the published settings (the 60-second cached document), for Shop the look (LOOK-2, LOOK-3).</summary>
public sealed class FeaturedLookSettings(ISender sender) : Application.Navigation.IFeaturedLookSettings
{
    public async Task<string?> PathAsync(CancellationToken cancellationToken)
    {
        var current = await sender.Send(new GetPublishedSettingsQuery(), cancellationToken);
        return current is null ? null : JsonNode.Parse(current.Json)?["featured"]?["path"]?.GetValue<string>();
    }
}
