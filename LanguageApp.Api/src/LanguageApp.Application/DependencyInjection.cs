using LanguageApp.Application.Translations;
using LanguageApp.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Application;

public static class DependencyInjection {
	public static IServiceCollection AddApplication(this IServiceCollection services) {
		services.AddSingleton(TimeProvider.System);
		services.AddScoped<ITranslationService, TranslationService>();
		services.AddScoped<IUserService, UserService>();
		services.AddScoped<IUserSettingsService, UserSettingsService>();
		return services;
	}
}
