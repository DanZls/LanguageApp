using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Translations;

internal sealed class TranslationService(
	IUserRepository users,
	ILearningInfoRepository learningInfos,
	IUserWordRepository userWords,
	IDictionaryCatalog dictionaries,
	IUnitOfWork unitOfWork,
	TimeProvider timeProvider
) : ITranslationService {

	// Returns the whole "current bucket" of due translations (see LearningBatchSelector), so the
	// client can walk through it without asking the server for every single word.
	public async Task<List<TranslationBatchItemDto>> GetTranslationBatchAsync(
		string userEmail,
		CancellationToken cancellationToken = default
	) {
		// A user without a settings row is added with default settings
		IReadOnlyList<string> names = await dictionaries.GetDictionaryNamesAsync(cancellationToken);
		UserSettings settings = await users.GetOrCreateSettingsAsync(userEmail, DictionaryNames.Default(names), cancellationToken);
		string dictionaryName = DictionaryNames.Resolve(names, settings.DictionaryName);
		IReadOnlyList<DictionaryEntry> entries = await dictionaries.GetEntriesAsync(dictionaryName, cancellationToken) ?? [];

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

		Dictionary<int, LearningProgress> progress = await learningInfos.GetProgressAsync(userEmail, dictionaryName, cancellationToken);
		HashSet<int> skipped = await userWords.GetSkippedIdsAsync(userEmail, dictionaryName, cancellationToken);

		// The lowest-frequency due entries; an entry without a progress row was never seen, so it is due
		List<LearningCandidate> candidates = [];
		foreach (DictionaryEntry entry in entries) {
			if (candidates.Count >= batchMaxSize)
				break;

			if (skipped.Contains(entry.TranslationId))
				continue;

			if (!progress.TryGetValue(entry.TranslationId, out LearningProgress? p)) {
				candidates.Add(new LearningCandidate(entry.TranslationId, null, null));
			} else if (p.LearnMeter < successfulAttemptsToLearn && (p.LastLearnAt == null || p.LastLearnAt < lastLearnCutoff)) {
				candidates.Add(new LearningCandidate(entry.TranslationId, p.LastViewAt, p.LastLearnAt));
			}
		}

		List<LearningCandidate> bucket = LearningBatchSelector.Select(candidates, batchMaxSize);

		Dictionary<int, byte[]> audio = await dictionaries.GetPronunciationsAsync(
			dictionaryName, bucket.Select(c => c.TranslationId).ToList(), cancellationToken);

		Dictionary<int, DictionaryEntry> entryById = entries.ToDictionary(e => e.TranslationId);
		List<TranslationBatchItemDto> result = new(bucket.Count);
		foreach (LearningCandidate item in bucket) {
			DictionaryEntry entry = entryById[item.TranslationId];
			result.Add(new TranslationBatchItemDto {
				DictionaryName = dictionaryName,
				TranslationId = entry.TranslationId,
				Term = entry.Term,
				TermExample = entry.TermExample,
				Translation = entry.Translation,
				TranslationWordForms = entry.TranslationWordForms,
				TranslationAlternatives = entry.TranslationAlternatives,
				TranslationExample = entry.TranslationExample,
				Audio = audio.GetValueOrDefault(entry.TranslationId),
				LastViewAt = item.LastViewAt,
			});
		}
		return result;
	}


	public async Task UpdateTranslationAsync(TranslationUpdateDto update, CancellationToken cancellationToken = default) {
		if (string.IsNullOrWhiteSpace(update.UserEmail))
			throw new ArgumentException("User email is required.");
		IReadOnlyList<DictionaryEntry> entries = await dictionaries.GetEntriesAsync(update.DictionaryName, cancellationToken)
			?? throw new ArgumentException($"Unknown dictionary '{update.DictionaryName}'.");
		DictionaryEntry? entry = entries.FirstOrDefault(e => e.TranslationId == update.TranslationId);
		if (entry == null)
			throw new ArgumentException($"Translation {update.TranslationId} is not in dictionary '{update.DictionaryName}'.");

		// A user without a settings row is added with default settings
		await users.GetOrCreateSettingsAsync(update.UserEmail, DictionaryNames.Default(await dictionaries.GetDictionaryNamesAsync(cancellationToken)), cancellationToken);

		if (update.IsMarked == true)
			await userWords.AddMarkedAsync(update.UserEmail, entry, cancellationToken);
		if (update.IsSkipped == true)
			await userWords.AddSkippedAsync(update.UserEmail, entry, cancellationToken);

		bool isViewed = update.IsViewed != null;
		bool isLearned = update.IsLearned == true;
		bool isSkipped = update.IsSkipped == true;
		if (!isViewed && !isLearned && !isSkipped) {
			await unitOfWork.SaveChangesAsync(cancellationToken);
			return;
		}

		// The progress row is created the first time the entry is viewed, learned or skipped
		TranslationLearningInfo? existing = await learningInfos.FindAsync(update.UserEmail, update.DictionaryName, update.TranslationId, cancellationToken);
		bool isFirstEncounter = existing == null;
		TranslationLearningInfo info = existing
			?? learningInfos.Add(new TranslationLearningInfo {
				UserEmail = update.UserEmail,
				DictionaryName = update.DictionaryName,
				TranslationId = update.TranslationId,
			});

		DateTimeOffset now = timeProvider.GetLocalNow();
		if (isViewed)
			info.MarkViewed(now, resetLearnMeter: !isLearned);
		if (isLearned)
			info.MarkLearned(now, isFirstEncounter);
		if (isLearned || isSkipped)
			info.CountAttempt();

		await unitOfWork.SaveChangesAsync(cancellationToken);
	}
}
