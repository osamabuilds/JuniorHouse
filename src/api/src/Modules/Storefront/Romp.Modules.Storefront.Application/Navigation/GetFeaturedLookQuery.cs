using MediatR;
using Microsoft.EntityFrameworkCore;
using Romp.Modules.Storefront.Application.Abstractions;
using Romp.Modules.Storefront.Application.Listings;

namespace Romp.Modules.Storefront.Application.Navigation;

/// <summary>The address of the product the owner published for Shop the look, or null; read from the published settings behind a port so this feature never reads the settings feature.</summary>
public interface IFeaturedLookSettings
{
    Task<string?> PathAsync(CancellationToken cancellationToken);
}

/// <summary>
/// The product the owner picked for the home hero's Shop the look card (docs/specs/storefront/shop-the-look, LOOK-3, LOOK-4): its listing tile,
/// or null when nothing is set or the product cannot be bought now.
/// </summary>
public sealed record GetFeaturedLookQuery : IRequest<ListingTileDto?>;

public sealed class GetFeaturedLookQueryHandler(IFeaturedLookSettings settings, IStorefrontReadDbContext db, IListingSettings listing, TimeProvider clock)
    : IRequestHandler<GetFeaturedLookQuery, ListingTileDto?>
{
    public async Task<ListingTileDto?> Handle(GetFeaturedLookQuery request, CancellationToken cancellationToken)
    {
        var path = await settings.PathAsync(cancellationToken);
        if (string.IsNullOrEmpty(path))
        {
            return null;
        }

        var id = await db.Products.AsNoTracking()
            .Where(p => p.Path == path && p.IsListable && p.IsAvailable)
            .Select(p => (long?)p.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (id is null)
        {
            return null;
        }

        var tiles = await ListingTiles.ByIdsAsync(db, [id.Value], new TileContext([], listing.LowStockThreshold, clock.GetUtcNow().AddDays(-listing.NewArrivalsDays)), cancellationToken);
        return tiles.FirstOrDefault();
    }
}
