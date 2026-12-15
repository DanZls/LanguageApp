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
			.Where(info => info.UserEmail == query.UserEmail)
			.OrderBy(info => info.Translation.TranslationId)
			.Take(query.MaxCount)
			.Select(info => new LearningCandidate(
				info.Id,
				info.LastViewAt,
				info.LastLearnAt,
				info.Translation.TranslationId!.Value))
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
				TermTranslation = info.Translation.TranslationText,
				AlternativeForms = info.Translation.TranslationWordForms,
				TermTranslationTags = info.Translation.TranslationTags,
				TermTranslationAudio = info.Translation.Pronunciation!.Audio,
			})
			.ToListAsync(cancellationToken);

	public Task<TranslationLearningInfo?> FindAsync(int learningInfoId, int translationId, CancellationToken cancellationToken = default) =>
		db.TranslationLearningInfos
			.Where(info => info.Id == learningInfoId && info.TranslationId == translationId)
			.FirstOrDefaultAsync(cancellationToken);
}
