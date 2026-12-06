using MediatR;
using Microsoft.EntityFrameworkCore;
using Romp.BuildingBlocks.Application.Paging;
using Romp.Modules.Storefront.Application.Abstractions;
using Romp.Modules.Storefront.Application.Listings;

namespace Romp.Modules.Storefront.Application.Navigation;

/// <summary>One category of one audience for the home page: its listing path, how many pieces can be bought now, and the newest piece's picture (CAT-1).</summary>
public sealed record CategoryCountDto(
    string GenderCode,
    string GenderName,
    string CategoryCode,
    string CategoryName,
    string Path,
    int Count,
    ListingImageDto? Image);

/// <summary>
/// Categories with listable, in-stock products and their counts (docs/specs/storefront/category-counts). <paramref name="Gender"/> is a lower-case
/// audience code or null for every audience. Names, paths and order come from the menu, so they are the lookup rows and the URL rules the menu
/// already follows.
/// </summary>
public sealed record GetCategoryCountsQuery(string? Gender, int Page, int PageSize) : IRequest<PagedResult<CategoryCountDto>>;

public sealed class GetCategoryCountsQueryHandler(IStorefrontReadDbContext db, ISender sender)
    : IRequestHandler<GetCategoryCountsQuery, PagedResult<CategoryCountDto>>
{
    public const int MaxPageSize = 100;

    public async Task<PagedResult<CategoryCountDto>> Handle(GetCategoryCountsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);

        var menu = await sender.Send(new GetMenuQuery(), cancellationToken);

        // One grouped query: the count and the newest product of every audience and category together (CAT-5).
        var groups = await db.Products.AsNoTracking()
            .Where(p => p.IsListable && p.IsAvailable)
            .GroupBy(p => new { p.GenderCode, p.CategoryCode })
            .Select(g => new
            {
                g.Key.GenderCode,
                g.Key.CategoryCode,
                Count = g.Count(),
                Newest = g.OrderByDescending(p => p.PublishedAt).ThenByDescending(p => p.Id).Select(p => p.Id).First(),
            })
            .ToListAsync(cancellationToken);

        var ordered = new List<(MenuAudienceDto Audience, MenuEntryDto Entry, int Count, long Newest)>();
        foreach (var audience in menu.Audiences.Where(a => request.Gender is null || string.Equals(a.Code, request.Gender, StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var entry in audience.Entries.Where(e => e.Kind == "category"))
            {
                var found = groups.FirstOrDefault(g => string.Equals(g.GenderCode, audience.Code, StringComparison.Ordinal) && string.Equals(g.CategoryCode, entry.Code, StringComparison.Ordinal));
                if (found is not null)
                {
                    ordered.Add((audience, entry, found.Count, found.Newest));
                }
            }
        }

        var slice = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        var images = slice.Count == 0 ? [] : await ListingTiles.ImagesAsync(db, [.. slice.Select(s => s.Newest)], cancellationToken);
        var items = slice.Select(s => new CategoryCountDto(
            s.Audience.Code.ToLowerInvariant(),
            s.Audience.Name,
            s.Entry.Code.ToLowerInvariant(),
            s.Entry.Label,
            s.Entry.Path,
            s.Count,
            images.GetValueOrDefault(s.Newest))).ToList();

        return new PagedResult<CategoryCountDto>(items, page, pageSize, ordered.Count);
    }
}
