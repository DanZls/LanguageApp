using LanguageApp.Application.Translations;
using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Abstractions;

public interface ILearningInfoRepository {
	/// <summary>The lowest-frequency translations still due for the user, without their audio.</summary>
	Task<IReadOnlyList<LearningCandidate>> GetDueCandidatesAsync(DueLearningQuery query, CancellationToken cancellationToken = default);

	Task<List<TranslationBatchItemDto>> GetBatchItemsAsync(IReadOnlyCollection<int> learningInfoIds, CancellationToken cancellationToken = default);

	/// <summary>Tracked entity, or null when the id/translation pair does not exist.</summary>
	Task<TranslationLearningInfo?> FindAsync(int learningInfoId, int translationId, CancellationToken cancellationToken = default);

	void AddRange(IEnumerable<TranslationLearningInfo> learningInfos);
}

public sealed record DueLearningQuery(
	string UserEmail,
	string Language1Tag,
	string Language2Tag,
	int SuccessfulAttemptsToLearn,
	DateTimeOffset LastLearnCutoff,
	int MaxCount
);

public sealed record LearningCandidate(
	int Id,
	DateTimeOffset? LastViewAt,
	DateTimeOffset? LastLearnAt,
	int FrequencyIndex
);
