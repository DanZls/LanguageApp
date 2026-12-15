namespace LanguageApp.Domain.Entities;

public class Translation {
	public int Id { get; set; }
	public string? DictionaryName { get; set; }
	// Frequency rank of the term (lower = more common); learning order follows it
	public int? TranslationId { get; set; }
	public string Term { get; set; } = "";
	public string TermMeaning { get; set; } = "";
	public string? TermExample { get; set; }
	// Column "Translation" (a property can't share its type's name)
	public string TranslationText { get; set; } = "";
	public string? TranslationExample { get; set; }
	public string? TranslationWordForms { get; set; }
	public string[] TranslationTags { get; set; } = [];

	public Pronunciation? Pronunciation { get; set; }
	public ICollection<TranslationLearningInfo> TranslationLearningInfos { get; set; } = [];
}
