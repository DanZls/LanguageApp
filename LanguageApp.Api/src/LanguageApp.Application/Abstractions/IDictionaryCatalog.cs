using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Abstractions;

/// <summary>Dictionaries and pronunciations served from the Resources folder (not the database).</summary>
public interface IDictionaryCatalog {
	/// <summary>Names of the available dictionaries, sorted.</summary>
	IReadOnlyList<string> DictionaryNames { get; }

	/// <summary>Entries ordered by ascending <see cref="DictionaryEntry.TranslationId"/>; null for an unknown dictionary.</summary>
	IReadOnlyList<DictionaryEntry>? GetEntries(string dictionaryName);

	/// <summary>Audio of the foreign word, or null when there is none.</summary>
	byte[]? GetPronunciation(string dictionaryName, int translationId);
}
