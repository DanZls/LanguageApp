namespace LanguageApp.Domain.Entities;

/// <summary>Audio of the translation term of a dictionary entry (table "Pronunciations").</summary>
public class Pronunciation {
	public int Id { get; set; }
	public string DictionaryName { get; set; } = "";
	public int TranslationId { get; set; }
	public byte[] Audio { get; set; } = [];
}
