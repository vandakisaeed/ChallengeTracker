using Microsoft.Extensions.Diagnostics.HealthChecks;
using ChallengTracker.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ChallengTracker.Infrastructure.Checks
{
    public class DbReadyHealthCheck : IHealthCheck
    {
        private readonly AppDbContext _db;
        public DbReadyHealthCheck(AppDbContext db) => _db = db;

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var canConnect = await _db.Database.CanConnectAsync(cancellationToken);
                if (!canConnect) return HealthCheckResult.Unhealthy("Cannot connect to database");

                // check pending migrations
                var pending = await _db.Database.GetPendingMigrationsAsync(cancellationToken);
                if (pending != null && pending.Any())
                {
                    return HealthCheckResult.Unhealthy($"Pending migrations: {string.Join(',', pending)}");
                }

                return HealthCheckResult.Healthy("Database ready");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Exception checking database readiness", ex);
            }
        }
    }
}
