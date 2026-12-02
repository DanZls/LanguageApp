using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Translations;

internal sealed class TranslationService(
	IUserRepository users,
	ILearningInfoRepository learningInfos,
	ITranslationRepository translations,
	IUnitOfWork unitOfWork,
	TimeProvider timeProvider
) : ITranslationService {

	// Returns the whole "current bucket" of due translations (see LearningBatchSelector), so the
	// client can walk through it without asking the server for every single word.
	public async Task<List<TranslationBatchItemDto>> GetTranslationBatchAsync(
		string userEmail,
		string language1Tag,
		string language2Tag,
		CancellationToken cancellationToken = default
	) {
		// Users without a saved row (or unknown emails) get defaults
		UserSettings settings = await users.GetSettingsByEmailAsync(userEmail, cancellationToken)
			?? new UserSettings();
		int batchMaxSize = settings.VocabularyBatchSize > 0
			? settings.VocabularyBatchSize
			: UserSettings.DefaultVocabularyBatchSize;
		int successfulAttemptsToLearn = settings.SuccessfulAttemptsToLearn > 0
			? settings.SuccessfulAttemptsToLearn
			: UserSettings.DefaultSuccessfulAttemptsToLearn;
		int daysAfterLastLearn = settings.DaysAfterLastLearn > 0
			? settings.DaysAfterLastLearn
			: UserSettings.DefaultDaysAfterLastLearn;

		// Translations learned on day D become available again on day D + N at 00:00,
		// so anything learned before the start of (today - (N - 1)) is due.
		DateTimeOffset now = timeProvider.GetLocalNow();
		DateTimeOffset lastLearnCutoff = new(now.Date.AddDays(-(daysAfterLastLearn - 1)), now.Offset);

		IReadOnlyList<LearningCandidate> candidates = await learningInfos.GetDueCandidatesAsync(
			new DueLearningQuery(userEmail, language1Tag, language2Tag, successfulAttemptsToLearn, lastLearnCutoff, batchMaxSize),
			cancellationToken);

		List<LearningCandidate> bucket = LearningBatchSelector.Select(candidates, batchMaxSize);
		if (bucket.Count == 0)
			return [];

		Dictionary<int, TranslationBatchItemDto> dtoById = (await learningInfos
			.GetBatchItemsAsync(bucket.Select(c => c.Id).ToList(), cancellationToken))
			.ToDictionary(dto => dto.TranslationLearningInfoId);

		List<TranslationBatchItemDto> result = [];
		foreach (LearningCandidate item in bucket) {
			// The row can disappear between the two queries (e.g. a concurrent write); skip it then
			if (!dtoById.TryGetValue(item.Id, out TranslationBatchItemDto? dto))
				continue;

			dto.FrequencyIndex = item.FrequencyIndex;
			dto.LastViewAt = item.LastViewAt;
			result.Add(dto);
		}
		return result;
	}


	public async Task UpdateTranslationAsync(TranslationUpdateDto update, CancellationToken cancellationToken = default) {
		TranslationLearningInfo info = await learningInfos.FindAsync(update.TranslationLearningInfoId, update.TranslationId, cancellationToken)
			?? throw new InvalidOperationException("Translation learning info not found.");

		DateTimeOffset now = timeProvider.GetLocalNow();
		if (update.IsViewed != null)
			info.MarkViewed(now, resetLearnMeter: update.IsLearned != true);
		if (update.IsLearned == true)
			info.MarkLearned(now);

		translations.SetFlags(update.TranslationId, update.IsTranslationFlagged, update.IsTranslationSkipped);

		await unitOfWork.SaveChangesAsync(cancellationToken);
	}
}
