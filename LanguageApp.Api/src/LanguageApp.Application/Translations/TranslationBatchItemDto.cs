namespace LanguageApp.Application.Translations;

// A dictionary entry served as part of a batch, with what the client needs to order it locally
public class TranslationBatchItemDto {
	public string DictionaryName { get; set; } = "";
	public int TranslationId { get; set; }
	public string Term { get; set; } = "";
	public string? TermExample { get; set; }
	public string Translation { get; set; } = "";
	public string? TranslationWordForms { get; set; }
	public List<string> TranslationAlternatives { get; set; } = [];
	public string? TranslationExample { get; set; }
	public byte[]? Audio { get; set; }
	public DateTimeOffset? LastViewAt { get; set; }
}
