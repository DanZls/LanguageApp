using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Abstractions;

public interface IUserWordRepository {
	/// <summary>TranslationIds the user skipped in a dictionary.</summary>
	Task<HashSet<int>> GetSkippedIdsAsync(string userEmail, string dictionaryName, CancellationToken cancellationToken = default);

	/// <summary>Adds the word to "Marked" unless it is already there (saved by the unit of work).</summary>
	Task AddMarkedAsync(string userEmail, DictionaryEntry entry, CancellationToken cancellationToken = default);

	/// <summary>Adds the word to "Skipped" unless it is already there (saved by the unit of work).</summary>
	Task AddSkippedAsync(string userEmail, DictionaryEntry entry, CancellationToken cancellationToken = default);
}
