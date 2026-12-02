using LanguageApp.Application.Tools;

namespace LanguageApp.Api.Endpoints;

// One-off maintenance jobs
internal static class TechEndpoints {
	public static IEndpointRouteBuilder MapTechEndpoints(this IEndpointRouteBuilder app) {
		var tech = app.MapGroup("/tech");

		tech.MapGet("/add-to-db-tables", async (IDictionaryImporter importer, CancellationToken cancellationToken) => {
			try {
				await importer.ImportRuDeTranslationsAsync(cancellationToken);
				return Results.Ok();
			}
			catch (Exception ex) {
				return Results.BadRequest(ExceptionDetailsFormatter.Format(ex));
			}
		});

		tech.MapGet("/generate-pronunciations-audio", async (IPronunciationGenerator generator, CancellationToken cancellationToken) => {
			try {
				await generator.GenerateGermanPronunciationsAsync(cancellationToken);
				return Results.Ok(new { saved = true });
			}
			catch (Exception ex) {
				return Results.BadRequest(ExceptionDetailsFormatter.Format(ex));
			}
		});

		tech.MapGet("/CombineDictionary", async (IDictionaryCombiner combiner, CancellationToken cancellationToken) => {
			try {
				await combiner.CombineDictionaryPagesAsync(cancellationToken);
				return Results.Ok();
			}
			catch (Exception ex) {
				return Results.BadRequest(ex.Message);
			}
		});

		return app;
	}
}
