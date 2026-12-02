namespace LanguageApp.Domain.Entities;

public class TranslationLearningInfo {
	public int Id { get; set; }
	public int UserId { get; set; }
	public int TranslationId { get; set; }
	public string? DictionaryName { get; set; }
	public DateTimeOffset? LastViewAt { get; set; }
	public DateTimeOffset? LastLearnAt { get; set; }
	public DateTimeOffset? FirstLearnAt { get; set; }
	public DateTimeOffset? SecondLearnAt { get; set; }
	public DateTimeOffset? ThirdLearnAt { get; set; }
	public int LearnMeter { get; set; }

	public User User { get; set; } = null!;
	public Translation Translation { get; set; } = null!;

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
