namespace LanguageApp.Domain.Entities;

/// <summary>A user's progress on one dictionary entry. The row is created when the entry is first viewed or learned.</summary>
public class TranslationLearningInfo {
	public int Id { get; set; }
	public string UserEmail { get; set; } = "";
	public string DictionaryName { get; set; } = "";
	public int TranslationId { get; set; }
	public int LearnMeter { get; set; }
	public DateTimeOffset? LastViewAt { get; set; }
	public DateTimeOffset? LastLearnAt { get; set; }

	/// <summary>Records that the user saw the translation. Unless it was also learned, the streak restarts.</summary>
	public void MarkViewed(DateTimeOffset at, bool resetLearnMeter) {
		LastViewAt = at;
		if (resetLearnMeter)
			LearnMeter = 0;
	}

	/// <summary>Records a successful learning attempt.</summary>
	public void MarkLearned(DateTimeOffset at) {
		LastLearnAt = at;
		LearnMeter += 1;
	}
}
