using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Abstractions;

public interface ILearningInfoRepository {
	/// <summary>Read-only progress of the user in a dictionary, keyed by TranslationId. Entries never seen have no row.</summary>
	Task<Dictionary<int, LearningProgress>> GetProgressAsync(string userEmail, string dictionaryName, CancellationToken cancellationToken = default);

	/// <summary>Tracked entity, or null when the entry was never viewed or learned by the user.</summary>
	Task<TranslationLearningInfo?> FindAsync(string userEmail, string dictionaryName, int translationId, CancellationToken cancellationToken = default);

	TranslationLearningInfo Add(TranslationLearningInfo info);
}

public sealed record LearningProgress(int LearnMeter, DateTimeOffset? LastViewAt, DateTimeOffset? LastLearnAt);

/// <summary>A due entry: its frequency rank is its TranslationId.</summary>
public sealed record LearningCandidate(
	int TranslationId,
	DateTimeOffset? LastViewAt,
	DateTimeOffset? LastLearnAt
);
