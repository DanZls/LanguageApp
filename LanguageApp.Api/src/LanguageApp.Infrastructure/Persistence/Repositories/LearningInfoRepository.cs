using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Infrastructure.Persistence.Repositories;

internal sealed class LearningInfoRepository(AppDbContext db) : ILearningInfoRepository {
	public async Task<Dictionary<int, LearningProgress>> GetProgressAsync(
		string userEmail,
		string dictionaryName,
		CancellationToken cancellationToken = default
	) =>
		await db.TranslationLearningInfos
			.AsNoTracking()
			.Where(info => info.UserEmail == userEmail && info.DictionaryName == dictionaryName)
			.Select(info => new { info.TranslationId, info.LearnMeter, info.LastViewAt, info.LastLearnAt })
			.ToDictionaryAsync(
				info => info.TranslationId,
				info => new LearningProgress(info.LearnMeter, info.LastViewAt, info.LastLearnAt),
				cancellationToken);

	public Task<TranslationLearningInfo?> FindAsync(
		string userEmail,
		string dictionaryName,
		int translationId,
		CancellationToken cancellationToken = default
	) =>
		db.TranslationLearningInfos
			.Where(info => info.UserEmail == userEmail && info.DictionaryName == dictionaryName && info.TranslationId == translationId)
			.FirstOrDefaultAsync(cancellationToken);

	public TranslationLearningInfo Add(TranslationLearningInfo info) => db.TranslationLearningInfos.Add(info).Entity;
}
