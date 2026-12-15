namespace LanguageApp.Domain.Entities;

/// <summary>One row of a dictionary file in Resources/Dictionaries. Not stored in the database.</summary>
public sealed class DictionaryEntry {
	/// <summary>Frequency rank inside the dictionary (1 = most common); also the key learning progress refers to.</summary>
	public int TranslationId { get; init; }
	public string Term { get; init; } = "";
	public string? TermWordForms { get; init; }
	public string? TermExample { get; init; }
	public string Translation { get; init; } = "";
	public string? TranslationWordForms { get; init; }
	public string? TranslationExample { get; init; }
}
