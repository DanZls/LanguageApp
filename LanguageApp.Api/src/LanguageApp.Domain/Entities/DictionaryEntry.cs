namespace LanguageApp.Domain.Entities;

/// <summary>One word of a dictionary (table "Dictionaries").</summary>
public class DictionaryEntry {
	public int Id { get; set; }
	public string DictionaryName { get; set; } = "";
	/// <summary>Frequency rank inside the dictionary (1 = most common); also the key learning progress refers to.</summary>
	public int TranslationId { get; set; }
	public string Term { get; set; } = "";
	public string? TermExample { get; set; }
	public string Translation { get; set; } = "";
	public string? TranslationWordForms { get; set; }
	/// <summary>Other translations of the same term (translations of the dictionary rows sharing this Term).</summary>
	public List<string> TranslationAlternatives { get; set; } = [];
	public string? TranslationExample { get; set; }
}
