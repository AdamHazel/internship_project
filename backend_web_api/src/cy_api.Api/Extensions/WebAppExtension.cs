using System.Text.Json;
using cy_api.Infrastructure.Data;
using cy_api.Infrastructure.Interfaces.Helpers;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;

namespace cy_api.Api.Extensions;

public static class WebAppExtension
{
    /// <summary>
    /// Initialise middleware for application.
    /// Add system endpoints for health checks
    /// </summary>
    public static WebApplication UseArcadePipeline(this WebApplication app)
    {
        app.Use(async (ctx, next) =>
        {
            await next();
            if (ctx.Response.Headers.TryGetValue("Set-Cookie", out var setCookies))
            {
                foreach (var c in setCookies)
                    ctx.RequestServices.GetRequiredService<ILoggerFactory>()
                        .CreateLogger("CookieLogger").LogInformation("Set-Cookie: {cookie}", c);
            }
        });
        
        app.UseHttpsRedirection();
        app.UseCors("DefaultCorsPolicy");
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        
        app.MapHealthChecks("/api/system/health");
        app.MapHealthChecks("/api/system/ready", new HealthCheckOptions
        {
            Predicate = r => r.Tags.Contains("ready"),
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";

                var response = new
                {
                    status = report.Status.ToString(),
                    checks = report.Entries.Select(e => new
                    {
                        name = e.Key,                    
                        status = e.Value.Status.ToString(),
                        error = e.Value.Exception?.Message
                    })
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        });
        
        // Dev-only docs
        if (app.Environment.IsDevelopment() ||
            app.Configuration.GetValue<bool>("OpenApi:Enabled"))
        {
            app.MapOpenApi();
            app.MapScalarApiReference("/docs", options =>
            {
                options.OpenApiRoutePattern = "/openapi/{documentName}.json";
                options.Title = "ArcadeBackend Available API-endpoints";
                options.Theme = ScalarTheme.Default;
                options.Layout = ScalarLayout.Modern;
                options.DarkMode = false;
            });
        }
        
        app.MapGet("/spaces/test", async (ISpacesService spaces) =>
        {
            var ok = await spaces.PingAsync();
            return Results.Ok(new { connected = ok });
        });

        return app;
    }

    /// <summary>
    /// Applies EF migrations/seed depending on env + flags,
    /// and bootstraps Identity (roles/admin).
    /// </summary>
    public static async Task InitializeDataAsync(this WebApplication app)
    {
        var config = app.Configuration;
        
        var resetOnStart = config.GetValue<bool?>("EFResetOnStart")
            ?? throw new InvalidOperationException("EF__ResetOnStart is a required key");
        
        await DbInitializer.MigrateAsync(app.Services, app.Environment.IsDevelopment(), resetOnStart);
    }
}