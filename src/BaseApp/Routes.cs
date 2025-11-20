namespace mindra;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

public static class Routes
{
    public static void RegisterRoutes(IEndpointRouteBuilder endpoints)
    {
        // Home route
        endpoints.MapControllerRoute(
            name: "home",
            pattern: "/",
            defaults: new { controller = "Home", action = "Index" });

        // User routes
        endpoints.MapControllerRoute(
            name: "userProfile",
            pattern: "/user/{id:int}",
            defaults: new { controller = "User", action = "Profile" });

        endpoints.MapControllerRoute(
            name: "userSettings",
            pattern: "/user/settings",
            defaults: new { controller = "User", action = "Settings" });

        // Blog routes
        endpoints.MapControllerRoute(
            name: "blog",
            pattern: "/blog/{slug?}",
            defaults: new { controller = "Blog", action = "Show" });

        // Catch-All Route (Like Laravel's `Route::fallback`)
        endpoints.MapFallbackToController("NotFound", "Error");
    }
}
