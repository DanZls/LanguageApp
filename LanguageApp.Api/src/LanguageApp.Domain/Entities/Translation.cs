namespace LanguageApp.Domain.Entities;

public class Translation {
	public int Id { get; set; }
	public int? FrequencyIndex { get; set; }
	public string? Language1Tag { get; set; }
	public string? Language2Tag { get; set; }
	public string Term { get; set; } = "";
	public string TermMeaning { get; set; } = "";
	public string TermTranslation { get; set; } = "";
	public string? AlternativeForms { get; set; }
	public string[] TermTranslationTags { get; set; } = [];
	public bool IsFlagged { get; set; }
	public bool IsSkipped { get; set; }

	public Pronunciation? Pronunciation { get; set; }
	public ICollection<TranslationLearningInfo> TranslationLearningInfos { get; set; } = [];
}
