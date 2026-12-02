using LanguageApp.Application.Abstractions;
using LanguageApp.Application.Tools;
using LanguageApp.Infrastructure.Dictionaries;
using LanguageApp.Infrastructure.Persistence;
using LanguageApp.Infrastructure.Persistence.Repositories;
using LanguageApp.Infrastructure.Speech;
using LanguageApp.Infrastructure.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Infrastructure;

public static class DependencyInjection {
	/// <summary>
	/// Registers everything except the database provider: call a provider extension
	/// (e.g. AddSqlServerPersistence) that registers <see cref="AppDbContext"/>.
	/// </summary>
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
		services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<ITranslationRepository, TranslationRepository>();
		services.AddScoped<ILearningInfoRepository, LearningInfoRepository>();

		services.Configure<AzureSpeechOptions>(configuration.GetSection(AzureSpeechOptions.SectionName));
		services.AddSingleton<ITextToSpeechService, AzureTextToSpeechService>();

		services.AddScoped<IDictionaryImporter, DictionaryImporter>();
		services.AddSingleton<IPronunciationGenerator, PronunciationGenerator>();
		services.AddSingleton<IDictionaryCombiner, DictionaryCombiner>();
		return services;
	}
}
