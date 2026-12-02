using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(AppDbContext db) : IUserRepository {
	public Task<int> GetIdByEmailAsync(string email, CancellationToken cancellationToken = default) =>
		db.Users
			.AsNoTracking()
			.Where(user => user.Email == email)
			.Select(user => user.Id)
			.FirstAsync(cancellationToken);

	public Task<User?> GetByEmailWithSettingsAsync(string email, CancellationToken cancellationToken = default) =>
		db.Users
			.Include(user => user.Settings)
			.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

	public Task<UserSettings?> GetSettingsByEmailAsync(string email, CancellationToken cancellationToken = default) =>
		db.UserSettings
			.AsNoTracking()
			.FirstOrDefaultAsync(settings => settings.User.Email == email, cancellationToken);

	public User Add(User user) => db.Users.Add(user).Entity;
}
