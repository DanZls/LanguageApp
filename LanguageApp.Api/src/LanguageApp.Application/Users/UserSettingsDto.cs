namespace LanguageApp.Application.Users;

public record UserSettingsDto(
	bool AutoPlayAudio,
	double AudioLoudness,
	string DictionaryName,
	int VocabularyBatchSize,
	int SuccessfulAttemptsToLearn,
	int DaysAfterLastLearn
);
