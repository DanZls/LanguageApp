using LanguageApp.Application.Users;

namespace LanguageApp.Api.Endpoints;

internal static class UserEndpoints {
	public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app) {
		app.MapGet("/api/user-settings", async (IUserSettingsService settings, string userEmail, CancellationToken cancellationToken) => {
			try {
				return Results.Ok(await settings.GetAsync(userEmail, cancellationToken));
			}
			catch (Exception ex) {
				return Results.BadRequest(new { error = ExceptionDetailsFormatter.Format(ex) });
			}
		});

		app.MapGet("/api/dictionaries", async (IUserSettingsService settings, CancellationToken cancellationToken) => {
			try {
				return Results.Ok(await settings.GetDictionaryNamesAsync(cancellationToken));
			}
			catch (Exception ex) {
				return Results.BadRequest(new { error = ExceptionDetailsFormatter.Format(ex) });
			}
		});

		app.MapPut("/api/user-settings", async (
			IUserSettingsService settings,
			string userEmail,
			UserSettingsDto dto,
			CancellationToken cancellationToken
		) => {
			try {
				return Results.Ok(await settings.SaveAsync(userEmail, dto, cancellationToken));
			}
			catch (Exception ex) {
				return Results.BadRequest(new { error = ExceptionDetailsFormatter.Format(ex) });
			}
		});

		return app;
	}
}
