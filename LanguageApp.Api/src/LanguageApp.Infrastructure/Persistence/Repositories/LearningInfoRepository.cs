using LanguageApp.Application.Abstractions;
using LanguageApp.Application.Translations;
using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Infrastructure.Persistence.Repositories;

internal sealed class LearningInfoRepository(AppDbContext db) : ILearningInfoRepository {
	public async Task<IReadOnlyList<LearningCandidate>> GetDueCandidatesAsync(
		DueLearningQuery query,
		CancellationToken cancellationToken = default
	) {
		// Lightweight projection (no audio blob); the lowest-frequency due translations
		return await db.TranslationLearningInfos
			.AsNoTracking()
			.Where(info => info.LearnMeter < query.SuccessfulAttemptsToLearn)
			.Where(info => info.LastLearnAt == null || info.LastLearnAt < query.LastLearnCutoff)
			.Where(info => info.User.Email == query.UserEmail)
			.Where(info => info.Translation.Language1Tag == query.Language1Tag)
			.Where(info => info.Translation.Language2Tag == query.Language2Tag)
			.Where(info => !info.Translation.IsSkipped)
			.OrderBy(info => info.Translation.FrequencyIndex)
			.Take(query.MaxCount)
			.Select(info => new LearningCandidate(
				info.Id,
				info.LastViewAt,
				info.LastLearnAt,
				info.Translation.FrequencyIndex!.Value))
			.ToListAsync(cancellationToken);
	}

	public Task<List<TranslationBatchItemDto>> GetBatchItemsAsync(
		IReadOnlyCollection<int> learningInfoIds,
		CancellationToken cancellationToken = default
	) =>
		db.TranslationLearningInfos
			.AsNoTracking()
			.Where(info => learningInfoIds.Contains(info.Id))
			.Select(info => new TranslationBatchItemDto {
				TranslationId = info.TranslationId,
				TranslationLearningInfoId = info.Id,
				Term = info.Translation.Term,
				TermMeaning = info.Translation.TermMeaning,
				TermTranslation = info.Translation.TermTranslation,
				AlternativeForms = info.Translation.AlternativeForms,
				TermTranslationTags = info.Translation.TermTranslationTags,
				TermTranslationAudio = info.Translation.Pronunciation!.Audio,
				IsTranslationFlagged = info.Translation.IsFlagged,
				IsTranslationSkipped = info.Translation.IsSkipped,
			})
			.ToListAsync(cancellationToken);

	public Task<TranslationLearningInfo?> FindAsync(int learningInfoId, int translationId, CancellationToken cancellationToken = default) =>
		db.TranslationLearningInfos
			.Where(info => info.Id == learningInfoId && info.TranslationId == translationId)
			.FirstOrDefaultAsync(cancellationToken);

	public void AddRange(IEnumerable<TranslationLearningInfo> learningInfos) =>
		db.TranslationLearningInfos.AddRange(learningInfos);
}
