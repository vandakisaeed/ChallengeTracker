using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Text.Json;

namespace ChallengTracker.Api.Endpoints
{
    public static class HealthEndpoints
    {
        public static void MapHealthEndpoints(this WebApplication app)
        {
            // Liveness: quick connectivity check
            app.MapHealthChecks("/health");

            // Readiness: includes DB readiness and pending migrations check
            app.MapHealthChecks("/ready", new HealthCheckOptions
            {
                Predicate = (check) => check.Name.Contains("Readiness"),
                ResponseWriter = async (context, report) =>
                {
                    context.Response.ContentType = "application/json";
                    var obj = new
                    {
                        status = report.Status.ToString(),
                        checks = report.Entries.Select(e => new { name = e.Key, status = e.Value.Status.ToString(), description = e.Value.Description })
                    };
                    await context.Response.WriteAsync(JsonSerializer.Serialize(obj));
                }
            });
        }
    }
}
