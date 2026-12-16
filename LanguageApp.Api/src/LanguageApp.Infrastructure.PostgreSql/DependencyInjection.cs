using LanguageApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace LanguageApp.Infrastructure.PostgreSql;

public static class DependencyInjection {
	public static IServiceCollection AddPostgreSqlPersistence(this IServiceCollection services, IConfiguration configuration) {
		string connectionString = BuildConnectionString(configuration);
		services.AddDbContext<AppDbContext>(options => options
			.UseNpgsql(
				connectionString,
				npgsqlOptions => npgsqlOptions
					.MigrationsAssembly(typeof(DependencyInjection).Assembly.GetName().Name)
					// Neon suspends idle computes; the first connection after that may fail or be slow
					.EnableRetryOnFailure(maxRetryCount: 6, maxRetryDelay: TimeSpan.FromSeconds(10), errorCodesToAdd: null))
			.ReplaceService<IModelCustomizer, PostgreSqlModelCustomizer>());
		return services;
	}

	/// <summary>
	/// Configuration: "Neon:NeonDatabaseUrlPooled" (used by default) or "Neon:NeonDatabaseUrl" (direct, used when
	/// "Neon:UseDirectConnection" is true, e.g. for migrations), or a regular "LanguageAppPostgreSqlConnectionString".
	/// Neon gives postgresql:// URLs, which Npgsql doesn't read, so they are converted.
	/// </summary>
	internal static string BuildConnectionString(IConfiguration configuration) {
		string? plain = configuration.GetConnectionString("LanguageAppPostgreSqlConnectionString");
		if (!string.IsNullOrWhiteSpace(plain))
			return plain;

		bool direct = bool.TryParse(configuration["Neon:UseDirectConnection"], out bool useDirect) && useDirect;
		string? url = direct
			? configuration["Neon:NeonDatabaseUrl"]
			: configuration["Neon:NeonDatabaseUrlPooled"] ?? configuration["Neon:NeonDatabaseUrl"];
		if (string.IsNullOrWhiteSpace(url))
			throw new InvalidOperationException("PostgreSQL is selected but neither 'Neon:NeonDatabaseUrl(Pooled)' nor the 'LanguageAppPostgreSqlConnectionString' connection string is configured.");
		return FromUrl(url);
	}

	internal static string FromUrl(string url) {
		Uri uri = new(url);
		string[] userInfo = uri.UserInfo.Split(':', 2);
		NpgsqlConnectionStringBuilder builder = new() {
			Host = uri.Host,
			Port = uri.IsDefaultPort || uri.Port < 0 ? 5432 : uri.Port,
			Database = uri.AbsolutePath.TrimStart('/'),
			Username = Uri.UnescapeDataString(userInfo[0]),
			Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
			SslMode = SslMode.Require,
			Timeout = 30,
			CommandTimeout = 60,
		};
		foreach (string pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)) {
			string[] kv = pair.Split('=', 2);
			string value = kv.Length > 1 ? Uri.UnescapeDataString(kv[1]) : "";
			switch (kv[0].ToLowerInvariant()) {
				case "sslmode" when Enum.TryParse(value.Replace("-", ""), true, out SslMode mode):
					builder.SslMode = mode;
					break;
				case "channel_binding" when Enum.TryParse(value, true, out ChannelBinding binding):
					builder.ChannelBinding = binding;
					break;
			}
		}
		return builder.ConnectionString;
	}
}
