using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Infrastructure.Persistence.Repositories;

internal sealed class UserWordRepository(AppDbContext db) : IUserWordRepository {
	public async Task<HashSet<int>> GetSkippedIdsAsync(string userEmail, string dictionaryName, CancellationToken cancellationToken = default) =>
		(await db.Skipped.AsNoTracking()
			.Where(w => w.UserEmail == userEmail && w.DictionaryName == dictionaryName)
			.Select(w => w.TranslationId)
			.ToListAsync(cancellationToken)).ToHashSet();

	public async Task AddMarkedAsync(string userEmail, DictionaryEntry entry, CancellationToken cancellationToken = default) {
		if (await db.Marked.AnyAsync(w => w.UserEmail == userEmail && w.DictionaryName == entry.DictionaryName && w.TranslationId == entry.TranslationId, cancellationToken))
			return;
		MarkedWord word = new() { UserEmail = userEmail };
		word.CopyFrom(entry);
		db.Marked.Add(word);
	}

	public async Task AddSkippedAsync(string userEmail, DictionaryEntry entry, CancellationToken cancellationToken = default) {
		if (await db.Skipped.AnyAsync(w => w.UserEmail == userEmail && w.DictionaryName == entry.DictionaryName && w.TranslationId == entry.TranslationId, cancellationToken))
			return;
		SkippedWord word = new() { UserEmail = userEmail };
		word.CopyFrom(entry);
		db.Skipped.Add(word);
	}
}
