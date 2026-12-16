namespace LanguageApp.Application.Translations;

public class TranslationUpdateDto {
	public string UserEmail { get; set; } = "";
	public string DictionaryName { get; set; } = "";
	public int TranslationId { get; set; }
	public bool? IsViewed { get; set; }
	public bool? IsLearned { get; set; }
	public bool? IsMarked { get; set; }
	public bool? IsSkipped { get; set; }
}
