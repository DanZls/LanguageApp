using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Users;

public interface IUserSettingsService {
	Task<UserSettingsDto> GetAsync(string userEmail, CancellationToken cancellationToken = default);
	Task<UserSettingsDto> SaveAsync(string userEmail, UserSettingsDto dto, CancellationToken cancellationToken = default);
}

internal sealed class UserSettingsService(IUserRepository users, IUnitOfWork unitOfWork) : IUserSettingsService {
	private static readonly string[] AllowedLanguages = ["ru", "de"];

	public async Task<UserSettingsDto> GetAsync(string userEmail, CancellationToken cancellationToken = default) {
		UserSettings? settings = await users.GetSettingsByEmailAsync(userEmail, cancellationToken);
		// Users without a saved row (or unknown emails) get defaults
		return ToDto(settings ?? new UserSettings());
	}

	public async Task<UserSettingsDto> SaveAsync(string userEmail, UserSettingsDto dto, CancellationToken cancellationToken = default) {
		Validate(dto);

		User user = await users.GetByEmailWithSettingsAsync(userEmail, cancellationToken)
			?? users.Add(new User { Email = userEmail });
		UserSettings settings = user.Settings ??= new UserSettings();
		settings.AutoPlayAudio = dto.AutoPlayAudio;
		settings.AudioLoudness = Math.Clamp(dto.AudioLoudness, 0, 1);
		settings.Language1Tag = dto.Language1Tag;
		settings.Language2Tag = dto.Language2Tag;
		settings.VocabularyBatchSize = dto.VocabularyBatchSize;
		settings.SuccessfulAttemptsToLearn = dto.SuccessfulAttemptsToLearn;
		settings.DaysAfterLastLearn = dto.DaysAfterLastLearn;
		await unitOfWork.SaveChangesAsync(cancellationToken);
		return ToDto(settings);
	}

	private static void Validate(UserSettingsDto dto) {
		if (!AllowedLanguages.Contains(dto.Language1Tag) || !AllowedLanguages.Contains(dto.Language2Tag))
			throw new ArgumentException("Unsupported language tag.");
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

	private static UserSettingsDto ToDto(UserSettings s) =>
		new(s.AutoPlayAudio, s.AudioLoudness, s.Language1Tag, s.Language2Tag, s.VocabularyBatchSize,
			s.SuccessfulAttemptsToLearn, s.DaysAfterLastLearn);
}
