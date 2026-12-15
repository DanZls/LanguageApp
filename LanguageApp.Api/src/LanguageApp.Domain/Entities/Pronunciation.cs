namespace LanguageApp.Domain.Entities;

public class Pronunciation {
	public int Id { get; set; }
	public string? DictionaryName { get; set; }
	public int TranslationId { get; set; }
	public byte[]? Audio { get; set; }

	public Translation Translation { get; set; } = null!;
}
