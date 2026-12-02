namespace LanguageApp.Domain.Entities;

public class UserSettings {
	public const int DefaultVocabularyBatchSize = 50;
	public const int MinVocabularyBatchSize = 5;
	public const int MaxVocabularyBatchSize = 200;
	public const int DefaultSuccessfulAttemptsToLearn = 2;
	public const int MinSuccessfulAttemptsToLearn = 1;
	public const int MaxSuccessfulAttemptsToLearn = 10;
	public const int DefaultDaysAfterLastLearn = 3;
	public const int MinDaysAfterLastLearn = 1;
	public const int MaxDaysAfterLastLearn = 365;

	// Shared primary key: one settings row per user
	public int UserId { get; set; }
	public User User { get; set; } = null!;

	public bool AutoPlayAudio { get; set; }
	public double AudioLoudness { get; set; } = 0.8;
	public string Language1Tag { get; set; } = "ru";
	public string Language2Tag { get; set; } = "de";
	public int VocabularyBatchSize { get; set; } = DefaultVocabularyBatchSize;
	public int SuccessfulAttemptsToLearn { get; set; } = DefaultSuccessfulAttemptsToLearn;
	public int DaysAfterLastLearn { get; set; } = DefaultDaysAfterLastLearn;
}
