namespace LanguageApp.Domain.Entities;

/// <summary>
/// A dictionary word a user put aside: same columns as "Dictionaries" plus the owner.
/// The words are copied, so the rows stay meaningful even if the dictionary is reloaded.
/// </summary>
public abstract class UserWord {
	public int Id { get; set; }
	public string UserEmail { get; set; } = "";
	public string DictionaryName { get; set; } = "";
	public int TranslationId { get; set; }
	public string Term { get; set; } = "";
	public string? TermWordForms { get; set; }
	public string? TermExample { get; set; }
	public string Translation { get; set; } = "";
	public string? TranslationWordForms { get; set; }
	public string? TranslationExample { get; set; }

	public void CopyFrom(DictionaryEntry entry) {
		DictionaryName = entry.DictionaryName;
		TranslationId = entry.TranslationId;
		Term = entry.Term;
		TermWordForms = entry.TermWordForms;
		TermExample = entry.TermExample;
		Translation = entry.Translation;
		TranslationWordForms = entry.TranslationWordForms;
		TranslationExample = entry.TranslationExample;
	}
}

/// <summary>Table "Marked": words the user marked on the frontend.</summary>
public class MarkedWord : UserWord;

/// <summary>Table "Skipped": words the user skipped; they are no longer offered for learning.</summary>
public class SkippedWord : UserWord;
