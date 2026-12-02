namespace LanguageApp.Application.Tools;

// One-off data preparation jobs, exposed through the /tech endpoints.

public interface IDictionaryImporter {
	Task ImportRuDeTranslationsAsync(CancellationToken cancellationToken = default);
}

public interface IPronunciationGenerator {
	Task GenerateGermanPronunciationsAsync(CancellationToken cancellationToken = default);
}

public interface IDictionaryCombiner {
	Task CombineDictionaryPagesAsync(CancellationToken cancellationToken = default);
}
