using Scalar.AspNetCore;

namespace Store.Api.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>Builds the HTTP request pipeline.</summary>
    public static WebApplication UseWebApi(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference("/docs");
        }

        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.UseCors(ServiceCollectionExtensions.ClientCorsPolicy);
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHealthChecks("/health");
        app.MapSinglePageApp();

        return app;
    }

    /// <summary>
    /// When the built web client is in wwwroot, serve index.html for client-side routes.
    /// Unknown /api routes still return 404 instead of the page.
    /// </summary>
    private static void MapSinglePageApp(this WebApplication app)
    {
        app.MapFallback("/api/{**path}", () => Results.NotFound());

        var indexFile = app.Environment.WebRootFileProvider.GetFileInfo("index.html");
        if (indexFile.Exists)
        {
            app.MapFallbackToFile("index.html");
        }
    }
}
