using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Romp.BuildingBlocks.Persistence;
using Romp.BuildingBlocks.Web;
using Romp.Modules.Storefront.Infrastructure;
using Romp.Modules.Storefront.Infrastructure.StorefrontSettings;

namespace Romp.Modules.Storefront.Tests.StorefrontSettings;

/// <summary>
/// SCRUM-206 task 12, ST-11 / SEC-08: every admin route needs a catalogue permission (401 without a user, 403 without the
/// permission), the public routes are explicitly anonymous, and the host will not expose the admin routes in production without real
/// authentication. The routes are the real ones from the module; authorization answers before any handler (or database) is reached.
/// </summary>
public sealed class StorefrontAdminSecurityTests
{
    private const string TestScheme = "TestRoles";

    private static async Task<WebApplication> StartAsync(string environment = "Production", bool enableAdminRoutes = true, bool realAuthentication = true)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = environment });
        builder.WebHost.UseTestServer();
        builder.Configuration["Storefront:EnableAdminRoutes"] = enableAdminRoutes ? "true" : "false";
        builder.Configuration["ConnectionStrings:Postgres"] = "Host=localhost;Database=unused;Username=x;Password=x";
        builder.Services.AddRompAuthorization(builder.Environment);
        if (realAuthentication)
        {
            builder.Services.AddAuthentication(TestScheme).AddScheme<AuthenticationSchemeOptions, PermissionHeaderHandler>(TestScheme, _ => { });
        }

        builder.Services.AddSingleton<IAuthorizationHandler, HeaderPermissionHandler>();
        builder.Services.AddSharedPersistence();
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Application.AssemblyReference).Assembly));
        var module = new StorefrontModule();
        module.RegisterServices(builder.Services, builder.Configuration);

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        module.MapEndpoints(app);
        await app.StartAsync();
        return app;
    }

    private static List<(string Method, string Path, RouteEndpoint Endpoint)> Routes(WebApplication app, string prefix) =>
        [.. app.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(e => e.RoutePattern.RawText!.StartsWith(prefix, StringComparison.Ordinal))
            .SelectMany(e => e.Metadata.GetRequiredMetadata<HttpMethodMetadata>().HttpMethods.Select(m => (
                m,
                e.RoutePattern.RawText!.Replace("{id:long}", "1", StringComparison.Ordinal).Replace("{slug}", "x", StringComparison.Ordinal),
                e)))];

    private static async Task<HttpStatusCode> SendAsync(WebApplication app, string method, string path, string? permissions)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (permissions is not null)
        {
            request.Headers.Add("X-Permissions", permissions);
        }

        if (method is "PUT" or "POST")
        {
            request.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
        }

        return (await app.GetTestClient().SendAsync(request)).StatusCode;
    }

    [Fact]
    [Trait("Spec", "ST-11")]
    [Trait("Spec", "SEC-08")]
    public async Task EveryAdminRoute_NeedsACataloguePermission_AndThereAreRoutes()
    {
        await using var app = await StartAsync();

        var routes = Routes(app, StorefrontSettingsEndpoints.AdminPrefix);

        Assert.True(routes.Count >= 15);
        Assert.All(routes, r => Assert.Equal(
            r.Method == "GET" ? Permissions.CatalogRead : Permissions.CatalogWrite,
            r.Endpoint.Metadata.GetOrderedMetadata<PermissionMetadata>()[^1].Code));
        Assert.Contains(routes, r => r is { Method: "POST", Path: $"{StorefrontSettingsEndpoints.AdminPrefix}/publish" });
    }

    [Fact]
    [Trait("Spec", "SRC-12")]
    [Trait("Spec", "SEC-08")]
    public async Task EverySearchAdminRoute_NeedsACataloguePermission_Is401WithoutAUser_And403WithoutIt()
    {
        await using var app = await StartAsync();

        var routes = Routes(app, Romp.Modules.Storefront.Infrastructure.Search.SearchAdminEndpoints.Prefix);

        Assert.Equal(5, routes.Count);
        Assert.All(routes, r => Assert.Equal(
            r.Method == "GET" ? Permissions.CatalogRead : Permissions.CatalogWrite,
            r.Endpoint.Metadata.GetOrderedMetadata<PermissionMetadata>()[^1].Code));
        foreach (var (method, path, _) in routes)
        {
            Assert.True(HttpStatusCode.Unauthorized == await SendAsync(app, method, path, null), $"{method} {path} without a user");
            Assert.True(HttpStatusCode.Forbidden == await SendAsync(app, method, path, "none"), $"{method} {path} with no permission");
            Assert.True(HttpStatusCode.Forbidden == await SendAsync(app, method, path, "ref.read,ops.admin,inventory.write"), $"{method} {path} with other permissions");
        }
    }

    [Fact]
    [Trait("Spec", "ST-11")]
    [Trait("Spec", "SEC-08")]
    public async Task EveryAdminRoute_Is401WithoutAUser_And403ForAUserWithoutThePermission()
    {
        await using var app = await StartAsync();

        foreach (var (method, path, _) in Routes(app, StorefrontSettingsEndpoints.AdminPrefix))
        {
            Assert.True(HttpStatusCode.Unauthorized == await SendAsync(app, method, path, null), $"{method} {path} without a user");
            Assert.True(HttpStatusCode.Forbidden == await SendAsync(app, method, path, "none"), $"{method} {path} with no permission");
            Assert.True(HttpStatusCode.Forbidden == await SendAsync(app, method, path, "ref.read,qc.write"), $"{method} {path} with other permissions");
        }
    }

    [Fact]
    [Trait("Spec", "ST-11")]
    public async Task ThePublicRoutes_AreExplicitlyAnonymous_ThroughThePublicPolicy()
    {
        await using var app = await StartAsync();

        var routes = Routes(app, StorefrontSettingsEndpoints.PublicPrefix);

        Assert.Equal(17, routes.Count); // settings and pages, menu, collections, home, categories (design-v10 category-counts), featured look (shop-the-look), listings (3), search (3), product page, product cards, recommendations and its event counter
        Assert.All(routes.Where(r => !r.Path.EndsWith("/recommendations/events", StringComparison.Ordinal)), r => Assert.Equal("GET", r.Method)); // the event counter is the one POST (REC-12)
        Assert.All(routes, r => Assert.Contains(r.Endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>(), a => a.Policy == Policies.Public));
        var policy = await app.Services.GetRequiredService<IAuthorizationPolicyProvider>().GetPolicyAsync(Policies.Public);
        Assert.Empty(policy!.AuthenticationSchemes);
        Assert.DoesNotContain(policy.Requirements, r => r is Microsoft.AspNetCore.Authorization.Infrastructure.DenyAnonymousAuthorizationRequirement);
    }

    [Fact]
    [Trait("Spec", "ST-11")]
    public async Task WithTheSwitchOff_TheAdminRoutesAreNotMapped_ButThePublicOnesAre()
    {
        await using var app = await StartAsync(enableAdminRoutes: false);

        Assert.Empty(Routes(app, StorefrontSettingsEndpoints.AdminPrefix));
        Assert.Equal(17, Routes(app, StorefrontSettingsEndpoints.PublicPrefix).Count); // 16 plus featured-look (docs/specs/storefront/shop-the-look)
        Assert.Equal(HttpStatusCode.NotFound, await SendAsync(app, "GET", $"{StorefrontSettingsEndpoints.AdminPrefix}/draft", "catalog.read"));
    }

    [Fact]
    [Trait("Spec", "ST-11")]
    public async Task Production_WithTheSwitchOnAndNoRealAuthentication_RefusesToStart() =>
        await Assert.ThrowsAsync<InvalidOperationException>(() => StartAsync(realAuthentication: false));

    [Theory]
    [Trait("Spec", "ST-11")]
    [InlineData(true, false, false, true)]
    [InlineData(true, false, true, false)]
    [InlineData(false, false, false, false)]
    [InlineData(true, true, false, false)]
    public void Guard_RefusesOnlyWhenEnabledOutsideDevelopmentWithoutRealAuthentication(bool enabled, bool developmentLike, bool realAuthentication, bool refuses)
    {
        var verify = () => StorefrontAdminRoutesGuard.Verify(enabled, developmentLike, realAuthentication, "Production");

        if (refuses)
        {
            Assert.Throws<InvalidOperationException>(verify);
        }
        else
        {
            verify();
        }
    }

    [Fact]
    [Trait("Spec", "SEC-08")]
    public void OnlyThePublicAndCustomerPoliciesRemain()
    {
        Assert.Equal("Public", Policies.Public);
        Assert.Equal(["Customer", "Public"], typeof(Policies).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static).Select(f => f.Name).Order());
    }

    /// <summary>Signs a caller in with the permissions named in the <c>X-Permissions</c> header (comma separated); no header means no user (401).</summary>
    private sealed class PermissionHeaderHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-Permissions", out var permissions))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var identity = new ClaimsIdentity(
                permissions.ToString().Split(',', StringSplitOptions.RemoveEmptyEntries).Select(p => new Claim("permission", p)).Append(new Claim(ClaimTypes.Name, "tester")),
                TestScheme);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), TestScheme)));
        }
    }

    /// <summary>Allows a permission requirement when the caller's claims carry it: a stand-in for the Identity module's handler.</summary>
    private sealed class HeaderPermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            if (context.User.HasClaim("permission", requirement.Code.Value))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
