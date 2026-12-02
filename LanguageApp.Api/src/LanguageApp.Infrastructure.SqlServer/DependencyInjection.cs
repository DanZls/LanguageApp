using LanguageApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Infrastructure.SqlServer;

public static class DependencyInjection {
	public const string ConnectionStringName = "LanguageAppDatabaseConnectionString";

	public static IServiceCollection AddSqlServerPersistence(this IServiceCollection services, IConfiguration configuration) {
		services.AddDbContext<AppDbContext>(options => options
			.UseSqlServer(
				configuration.GetConnectionString(ConnectionStringName),
				sqlOptions => sqlOptions
					.MigrationsAssembly(typeof(DependencyInjection).Assembly.GetName().Name)
					.EnableRetryOnFailure(
						maxRetryCount: 12,
						maxRetryDelay: TimeSpan.FromSeconds(10),
						errorNumbersToAdd: null))
			.ReplaceService<IModelCustomizer, SqlServerModelCustomizer>());
		return services;
	}
}
