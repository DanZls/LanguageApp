using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(AppDbContext db) : IUserRepository {
	public async Task<UserSettings> GetOrCreateSettingsAsync(
		string userEmail,
		string defaultDictionaryName,
		CancellationToken cancellationToken = default
	) {
		UserSettings? settings = await FindAsync(userEmail, cancellationToken);
		if (settings != null)
			return settings;

		settings = db.UserSettings.Add(new UserSettings { UserEmail = userEmail, DictionaryName = defaultDictionaryName }).Entity;
		try {
			await db.SaveChangesAsync(cancellationToken);
			return settings;
		}
		catch (DbUpdateException) {
			// A concurrent request added the same user first; use its row
			db.Entry(settings).State = EntityState.Detached;
			return await FindAsync(userEmail, cancellationToken) ?? throw new InvalidOperationException("Could not create user settings.");
		}
	}

	private Task<UserSettings?> FindAsync(string userEmail, CancellationToken cancellationToken) =>
		db.UserSettings.FirstOrDefaultAsync(settings => settings.UserEmail == userEmail, cancellationToken);
}
