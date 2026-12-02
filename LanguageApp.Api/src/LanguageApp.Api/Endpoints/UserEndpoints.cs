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

		app.MapGet("/api/add-user", async (IUserService users, CancellationToken cancellationToken) => {
			try {
				await users.AddUserAsync("dan.zloschastiev@gmail.com", cancellationToken);
				await users.AddLearningInfosAsync("dan.zloschastiev@gmail.com", "ru", "de", cancellationToken);
				return Results.Ok();
			}
			catch (Exception ex) {
				return Results.BadRequest(ExceptionDetailsFormatter.Format(ex));
			}
		});

		return app;
	}
}
