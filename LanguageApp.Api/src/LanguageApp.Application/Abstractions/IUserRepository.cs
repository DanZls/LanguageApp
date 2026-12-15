using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Abstractions;

public interface IUserRepository {
	/// <summary>
	/// Tracked settings of the user. A user without a row is added (and saved) with default settings
	/// using <paramref name="defaultDictionaryName"/>.
	/// </summary>
	Task<UserSettings> GetOrCreateSettingsAsync(string userEmail, string defaultDictionaryName, CancellationToken cancellationToken = default);
}
