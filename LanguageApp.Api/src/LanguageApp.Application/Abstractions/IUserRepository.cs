using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Abstractions;

public interface IUserRepository {
	Task<User?> GetByEmailWithSettingsAsync(string email, CancellationToken cancellationToken = default);
	/// <summary>Read-only lookup; null when the user has no saved settings.</summary>
	Task<UserSettings?> GetSettingsByEmailAsync(string email, CancellationToken cancellationToken = default);
	User Add(User user);
}
