using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using LanguageApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageApp.Infrastructure.Dictionaries;

/// <summary>
/// Dictionaries live in the database. The words (small) are cached in memory and refreshed periodically,
/// so adding a dictionary shows up within <see cref="RefreshInterval"/>. Audio is read per batch, never cached.
/// </summary>
internal sealed class DictionaryCatalog(IServiceScopeFactory scopes, TimeProvider timeProvider) : IDictionaryCatalog {
	private static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(5);

	private readonly SemaphoreSlim loadLock = new(1, 1);
	private Snapshot? snapshot;

	public async Task<IReadOnlyList<string>> GetDictionaryNamesAsync(CancellationToken cancellationToken = default) =>
		(await GetSnapshotAsync(cancellationToken)).Names;

	public async Task<IReadOnlyList<DictionaryEntry>?> GetEntriesAsync(string dictionaryName, CancellationToken cancellationToken = default) =>
		(await GetSnapshotAsync(cancellationToken)).Entries.GetValueOrDefault(dictionaryName);

	public async Task<Dictionary<int, byte[]>> GetPronunciationsAsync(
		string dictionaryName,
		IReadOnlyCollection<int> translationIds,
		CancellationToken cancellationToken = default
	) {
		if (translationIds.Count == 0)
			return [];

		using IServiceScope scope = scopes.CreateScope();
		AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
		return await db.Pronunciations
			.AsNoTracking()
			.Where(p => p.DictionaryName == dictionaryName && translationIds.Contains(p.TranslationId))
			.Select(p => new { p.TranslationId, p.Audio })
			.ToDictionaryAsync(p => p.TranslationId, p => p.Audio, cancellationToken);
	}

	private async Task<Snapshot> GetSnapshotAsync(CancellationToken cancellationToken) {
		Snapshot? current = snapshot;
		if (current != null && timeProvider.GetUtcNow() - current.LoadedAt < RefreshInterval)
			return current;

		await loadLock.WaitAsync(cancellationToken);
		try {
			current = snapshot;
			if (current != null && timeProvider.GetUtcNow() - current.LoadedAt < RefreshInterval)
				return current;

			using IServiceScope scope = scopes.CreateScope();
			AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
			List<DictionaryEntry> all = await db.Dictionaries
				.AsNoTracking()
				.OrderBy(entry => entry.DictionaryName)
				.ThenBy(entry => entry.TranslationId)
				.ToListAsync(cancellationToken);

			Dictionary<string, IReadOnlyList<DictionaryEntry>> byName = all
				.GroupBy(entry => entry.DictionaryName)
				.ToDictionary(group => group.Key, group => (IReadOnlyList<DictionaryEntry>)group.ToList());
			snapshot = new Snapshot(
				timeProvider.GetUtcNow(),
				byName.Keys.OrderBy(name => name, StringComparer.Ordinal).ToList(),
				byName);
			return snapshot;
		}
		finally {
			loadLock.Release();
		}
	}

	private sealed record Snapshot(
		DateTimeOffset LoadedAt,
		IReadOnlyList<string> Names,
		Dictionary<string, IReadOnlyList<DictionaryEntry>> Entries);
}
