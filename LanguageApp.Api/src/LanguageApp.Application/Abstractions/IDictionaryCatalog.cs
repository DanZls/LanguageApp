using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Abstractions;

public interface IDictionaryCatalog {
	/// <summary>Names of the available dictionaries, sorted.</summary>
	Task<IReadOnlyList<string>> GetDictionaryNamesAsync(CancellationToken cancellationToken = default);

	/// <summary>Entries ordered by ascending <see cref="DictionaryEntry.TranslationId"/>; null for an unknown dictionary.</summary>
	Task<IReadOnlyList<DictionaryEntry>?> GetEntriesAsync(string dictionaryName, CancellationToken cancellationToken = default);

	/// <summary>Audio of the given entries, keyed by TranslationId; entries without audio are absent.</summary>
	Task<Dictionary<int, byte[]>> GetPronunciationsAsync(string dictionaryName, IReadOnlyCollection<int> translationIds, CancellationToken cancellationToken = default);
}
