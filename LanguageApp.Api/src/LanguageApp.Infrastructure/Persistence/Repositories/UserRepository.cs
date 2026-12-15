using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(AppDbContext db) : IUserRepository {
	public Task<UserSettings?> FindSettingsAsync(string userEmail, CancellationToken cancellationToken = default) =>
		db.UserSettings.FirstOrDefaultAsync(settings => settings.UserEmail == userEmail, cancellationToken);

	public Task<UserSettings?> GetSettingsByEmailAsync(string userEmail, CancellationToken cancellationToken = default) =>
		db.UserSettings
			.AsNoTracking()
			.FirstOrDefaultAsync(settings => settings.UserEmail == userEmail, cancellationToken);

	public UserSettings Add(UserSettings settings) => db.UserSettings.Add(settings).Entity;
}
