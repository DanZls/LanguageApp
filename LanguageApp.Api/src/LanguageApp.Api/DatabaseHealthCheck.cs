using System.Diagnostics;
using LanguageApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace LanguageApp.Api;

/// <summary>Connects to the active database, counts the dictionary rows and reports provider and latency.</summary>
internal sealed class DatabaseHealthCheck(AppDbContext db) : IHealthCheck {
	public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default) {
		string provider = db.Database.ProviderName ?? "unknown";
		Stopwatch stopwatch = Stopwatch.StartNew();
		try {
			int words = await db.Dictionaries.CountAsync(cancellationToken);
			return HealthCheckResult.Healthy("Database is reachable.", new Dictionary<string, object> {
				["provider"] = provider,
				["dictionaryRows"] = words,
				["elapsedMs"] = stopwatch.ElapsedMilliseconds,
			});
		} catch (Exception ex) {
			return HealthCheckResult.Unhealthy($"Database is not reachable: {ex.GetBaseException().Message}", data: new Dictionary<string, object> {
				["provider"] = provider,
				["elapsedMs"] = stopwatch.ElapsedMilliseconds,
			});
		}
	}
}
