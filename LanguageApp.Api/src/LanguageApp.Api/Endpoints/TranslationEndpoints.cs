using LanguageApp.Application.Translations;

namespace LanguageApp.Api.Endpoints;

internal static class TranslationEndpoints {
	public static IEndpointRouteBuilder MapTranslationEndpoints(this IEndpointRouteBuilder app) {
		app.MapGet("/api/get-translation-batch", async (
			ITranslationService translations,
			string userEmail,
			string language1Tag,
			string language2Tag,
			CancellationToken cancellationToken
		) => {
			try {
				return Results.Ok(await translations.GetTranslationBatchAsync(userEmail, language1Tag, language2Tag, cancellationToken));
			}
			catch (Exception ex) {
				return Results.BadRequest(new { error = ExceptionDetailsFormatter.Format(ex) });
			}
		});

		app.MapPatch("/api/update-translation", async (
			ITranslationService translations,
			TranslationUpdateDto translationUpdate,
			CancellationToken cancellationToken
		) => {
			try {
				await translations.UpdateTranslationAsync(translationUpdate, cancellationToken);
				return Results.Ok();
			}
			catch (Exception ex) {
				return Results.BadRequest(new { error = ExceptionDetailsFormatter.Format(ex) });
			}
		});

		return app;
	}
}
