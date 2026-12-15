namespace LanguageApp.Application.Abstractions;

public interface ITranslationRepository {
	/// <summary>Stages an update of the given flags only (null = leave unchanged); persisted by <see cref="IUnitOfWork"/>.</summary>
	void SetFlags(int translationId, bool? isFlagged, bool? isSkipped);
}
