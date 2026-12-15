namespace LanguageApp.Application.Translations;

public interface ITranslationService {
	Task<List<TranslationBatchItemDto>> GetTranslationBatchAsync(
		string userEmail, CancellationToken cancellationToken = default);

	Task UpdateTranslationAsync(TranslationUpdateDto update, CancellationToken cancellationToken = default);
}
