using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Abstractions;

public interface IUserRepository {
	/// <summary>Tracked lookup for updating; null when the user has no saved settings.</summary>
	Task<UserSettings?> FindSettingsAsync(string userEmail, CancellationToken cancellationToken = default);
	/// <summary>Read-only lookup; null when the user has no saved settings.</summary>
	Task<UserSettings?> GetSettingsByEmailAsync(string userEmail, CancellationToken cancellationToken = default);
	UserSettings Add(UserSettings settings);
}
