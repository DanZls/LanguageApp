using LanguageApp.Application.Abstractions;
using LanguageApp.Infrastructure.Dictionaries;
using LanguageApp.Infrastructure.Persistence;
using LanguageApp.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Infrastructure;

public static class DependencyInjection {
	/// <summary>
	/// Registers everything except the database provider: call a provider extension
	/// (e.g. AddPostgreSqlPersistence) that registers <see cref="AppDbContext"/>.
	/// </summary>
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
		services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
		services.AddSingleton<IDictionaryCatalog, DictionaryCatalog>();
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<ILearningInfoRepository, LearningInfoRepository>();
		services.AddScoped<IUserWordRepository, UserWordRepository>();
		return services;
	}
}
