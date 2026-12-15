using LanguageApp.Application.Abstractions;
using LanguageApp.Application.Translations;
using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Users;

public interface IUserSettingsService {
	Task<UserSettingsDto> GetAsync(string userEmail, CancellationToken cancellationToken = default);
	IReadOnlyList<string> GetDictionaryNames();
	Task<UserSettingsDto> SaveAsync(string userEmail, UserSettingsDto dto, CancellationToken cancellationToken = default);
}

internal sealed class UserSettingsService(IUserRepository users, IDictionaryCatalog dictionaries, IUnitOfWork unitOfWork) : IUserSettingsService {
	public IReadOnlyList<string> GetDictionaryNames() => dictionaries.DictionaryNames;

	public async Task<UserSettingsDto> GetAsync(string userEmail, CancellationToken cancellationToken = default) {
		// A user without a settings row is added with default settings
		UserSettings settings = await users.GetOrCreateSettingsAsync(userEmail, DictionaryNames.Default(dictionaries), cancellationToken);
		return ToDto(settings);
	}

	public async Task<UserSettingsDto> SaveAsync(string userEmail, UserSettingsDto dto, CancellationToken cancellationToken = default) {
		Validate(dto);

		UserSettings settings = await users.GetOrCreateSettingsAsync(userEmail, DictionaryNames.Default(dictionaries), cancellationToken);
		settings.AutoPlayAudio = dto.AutoPlayAudio;
		settings.AudioLoudness = Math.Clamp(dto.AudioLoudness, 0, 1);
		settings.DictionaryName = dto.DictionaryName;
		settings.VocabularyBatchSize = dto.VocabularyBatchSize;
		settings.SuccessfulAttemptsToLearn = dto.SuccessfulAttemptsToLearn;
		settings.DaysAfterLastLearn = dto.DaysAfterLastLearn;
		await unitOfWork.SaveChangesAsync(cancellationToken);
		return ToDto(settings);
	}

	private void Validate(UserSettingsDto dto) {
		if (!dictionaries.DictionaryNames.Contains(dto.DictionaryName))
			throw new ArgumentException("Unknown dictionary.");
		if (dto.VocabularyBatchSize is < UserSettings.MinVocabularyBatchSize or > UserSettings.MaxVocabularyBatchSize)
			throw new ArgumentException(
				$"Batch size must be between {UserSettings.MinVocabularyBatchSize} and {UserSettings.MaxVocabularyBatchSize}.");
		if (dto.SuccessfulAttemptsToLearn is < UserSettings.MinSuccessfulAttemptsToLearn or > UserSettings.MaxSuccessfulAttemptsToLearn)
			throw new ArgumentException(
				$"Successful attempts must be between {UserSettings.MinSuccessfulAttemptsToLearn} and {UserSettings.MaxSuccessfulAttemptsToLearn}.");
		if (dto.DaysAfterLastLearn is < UserSettings.MinDaysAfterLastLearn or > UserSettings.MaxDaysAfterLastLearn)
			throw new ArgumentException(
				$"Days after last learn must be between {UserSettings.MinDaysAfterLastLearn} and {UserSettings.MaxDaysAfterLastLearn}.");
		if (double.IsNaN(dto.AudioLoudness))
			throw new ArgumentException("Invalid audio loudness.");
	}

	private UserSettingsDto ToDto(UserSettings s) =>
		new(s.AutoPlayAudio, s.AudioLoudness, DictionaryNames.Resolve(dictionaries, s.DictionaryName), s.VocabularyBatchSize,
			s.SuccessfulAttemptsToLearn, s.DaysAfterLastLearn);
}
