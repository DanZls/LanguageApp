using LanguageApp.Application.Abstractions;
using LanguageApp.Application.Translations;
using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Users;

public interface IUserSettingsService {
	Task<UserSettingsDto> GetAsync(string userEmail, CancellationToken cancellationToken = default);
	Task<IReadOnlyList<string>> GetDictionaryNamesAsync(CancellationToken cancellationToken = default);
	Task<UserSettingsDto> SaveAsync(string userEmail, UserSettingsDto dto, CancellationToken cancellationToken = default);
}

internal sealed class UserSettingsService(IUserRepository users, IDictionaryCatalog dictionaries, IUnitOfWork unitOfWork) : IUserSettingsService {
	public Task<IReadOnlyList<string>> GetDictionaryNamesAsync(CancellationToken cancellationToken = default) =>
		dictionaries.GetDictionaryNamesAsync(cancellationToken);

	public async Task<UserSettingsDto> GetAsync(string userEmail, CancellationToken cancellationToken = default) {
		// A user without a settings row is added with default settings
		IReadOnlyList<string> names = await dictionaries.GetDictionaryNamesAsync(cancellationToken);
		UserSettings settings = await users.GetOrCreateSettingsAsync(userEmail, DictionaryNames.Default(names), cancellationToken);
		return ToDto(settings, names);
	}

	public async Task<UserSettingsDto> SaveAsync(string userEmail, UserSettingsDto dto, CancellationToken cancellationToken = default) {
		IReadOnlyList<string> names = await dictionaries.GetDictionaryNamesAsync(cancellationToken);
		Validate(dto, names);

		UserSettings settings = await users.GetOrCreateSettingsAsync(userEmail, DictionaryNames.Default(names), cancellationToken);
		settings.AutoPlayAudio = dto.AutoPlayAudio;
		settings.AudioLoudness = Math.Clamp(dto.AudioLoudness, 0, 1);
		settings.DictionaryName = dto.DictionaryName;
		settings.VocabularyBatchSize = dto.VocabularyBatchSize;
		settings.SuccessfulAttemptsToLearn = dto.SuccessfulAttemptsToLearn;
		settings.DaysAfterLastLearn = dto.DaysAfterLastLearn;
		await unitOfWork.SaveChangesAsync(cancellationToken);
		return ToDto(settings, names);
	}

	private static void Validate(UserSettingsDto dto, IReadOnlyList<string> names) {
		if (!names.Contains(dto.DictionaryName))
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

	private static UserSettingsDto ToDto(UserSettings s, IReadOnlyList<string> names) =>
		new(s.AutoPlayAudio, s.AudioLoudness, DictionaryNames.Resolve(names, s.DictionaryName), s.VocabularyBatchSize,
			s.SuccessfulAttemptsToLearn, s.DaysAfterLastLearn);
}
