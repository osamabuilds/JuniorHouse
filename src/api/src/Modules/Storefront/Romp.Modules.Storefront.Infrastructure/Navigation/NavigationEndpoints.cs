using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Net.Http.Headers;
using Romp.BuildingBlocks.Web;
using Romp.Modules.Storefront.Application.Navigation;
using Romp.Modules.Storefront.Infrastructure.StorefrontSettings;

namespace Romp.Modules.Storefront.Infrastructure.Navigation;

/// <summary>The anonymous navigation reads (NAV-1..9). No request input: the menu is the same for every visitor.</summary>
public static class NavigationEndpoints
{
    public static void MapPublicNavigationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapSecuredGroup(StorefrontSettingsEndpoints.PublicPrefix, Policies.Public).WithTags("Storefront");

        group.MapGet("/home", async (HttpContext http, ISender sender, CancellationToken cancellationToken) =>
        {
            http.Response.Headers[HeaderNames.CacheControl] = "public, max-age=60";
            return Results.Ok(await sender.Send(new GetHomeQuery(), cancellationToken));
        });

        // Category counts and pictures for the home page (docs/specs/storefront/category-counts, CAT-1..6).
        group.MapGet("/categories", async (HttpContext http, ISender sender, CancellationToken cancellationToken) =>
        {
            var query = http.Request.Query;
            string? One(string key) => query.TryGetValue(key, out var v) && v.Count > 0 ? v[0] : null;
            var gender = One("gender");
            if (gender is not null && !IsCode(gender))
            {
                return Results.Problem(title: "The audience is not valid.", statusCode: StatusCodes.Status400BadRequest);
            }

            if (!TryNumber(One("page"), 1, out var page) || !TryNumber(One("pageSize"), 25, out var pageSize))
            {
                return Results.Problem(title: "The page and page size must be whole numbers.", statusCode: StatusCodes.Status400BadRequest);
            }

            http.Response.Headers[HeaderNames.CacheControl] = "public, max-age=60";
            return Results.Ok(await sender.Send(new GetCategoryCountsQuery(gender, page, pageSize), cancellationToken));
        });

        // The product Shop the look features (docs/specs/storefront/shop-the-look, LOOK-3, LOOK-7): one tile, or nothing.
        group.MapGet("/featured-look", async (HttpContext http, ISender sender, CancellationToken cancellationToken) =>
        {
            http.Response.Headers[HeaderNames.CacheControl] = "public, max-age=60";
            var tile = await sender.Send(new Application.Navigation.GetFeaturedLookQuery(), cancellationToken);
            return tile is null ? Results.NoContent() : Results.Ok(tile);
        });

        group.MapGet("/menu", async (HttpContext http, ISender sender, CancellationToken cancellationToken) =>
        {
            http.Response.Headers[HeaderNames.CacheControl] = "public, max-age=60";
            return Results.Ok(await sender.Send(new GetMenuQuery(), cancellationToken));
        });
    }

    private static bool IsCode(string value) => value.Length is > 0 and <= 40 && value.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-');

    private static bool TryNumber(string? text, int fallback, out int value)
    {
        value = fallback;
        return text is null || (int.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out value) && value is > 0 and < 10_000);
    }
}
