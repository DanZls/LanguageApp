namespace LanguageApp.Domain.Entities;

/// <summary>A user's progress on one dictionary entry. The row is created when the entry is first viewed or learned.</summary>
public class TranslationLearningInfo {
	public int Id { get; set; }
	public string UserEmail { get; set; } = "";
	public string DictionaryName { get; set; } = "";
	public int TranslationId { get; set; }
	public int LearnMeter { get; set; }
	/// <summary>How many times the entry was learned or skipped.</summary>
	public int LearnAttempts { get; set; }
	public DateTimeOffset? LastViewAt { get; set; }
	public DateTimeOffset? LastLearnAt { get; set; }

	/// <summary>Records that the user saw the translation. Unless it was also learned, the streak restarts.</summary>
	public void MarkViewed(DateTimeOffset at, bool resetLearnMeter) {
		LastViewAt = at;
		if (resetLearnMeter)
			LearnMeter = 0;
	}

	/// <summary>
	/// Records a successful learning attempt. A word learned the first time the user encounters it was
	/// already familiar, so it counts twice.
	/// </summary>
	public void MarkLearned(DateTimeOffset at, bool isFirstEncounter) {
		LastLearnAt = at;
		LearnMeter += isFirstEncounter ? 2 : 1;
	}

	/// <summary>Counts a learned or skipped event; call once per update, however many of the two it carries.</summary>
	public void CountAttempt() => LearnAttempts += 1;
}
