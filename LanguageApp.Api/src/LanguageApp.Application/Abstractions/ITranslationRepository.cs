namespace LanguageApp.Application.Abstractions;

public interface ITranslationRepository {
	Task<List<int>> GetIdsByLanguagePairAsync(string language1Tag, string language2Tag, CancellationToken cancellationToken = default);

	/// <summary>Stages an update of the given flags only (null = leave unchanged); persisted by <see cref="IUnitOfWork"/>.</summary>
	void SetFlags(int translationId, bool? isFlagged, bool? isSkipped);
}
