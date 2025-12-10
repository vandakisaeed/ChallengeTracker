using Microsoft.Extensions.Diagnostics.HealthChecks;
using ChallengTracker.Infrastructure;

namespace ChallengTracker.Infrastructure.Checks
{
    public class DbHealthCheck : IHealthCheck
    {
        private readonly AppDbContext _db;
        public DbHealthCheck(AppDbContext db) => _db = db;

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var canConnect = await _db.Database.CanConnectAsync(cancellationToken);
                return canConnect ? HealthCheckResult.Healthy("Database reachable") : HealthCheckResult.Unhealthy("Cannot connect to database");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Exception checking database", ex);
            }
        }
    }
}
