namespace LanguageApp.Application.Translations;

public interface ITranslationService {
	Task<List<TranslationBatchItemDto>> GetTranslationBatchAsync(
		string userEmail, string language1Tag, string language2Tag, CancellationToken cancellationToken = default);

	Task UpdateTranslationAsync(TranslationUpdateDto update, CancellationToken cancellationToken = default);
}
