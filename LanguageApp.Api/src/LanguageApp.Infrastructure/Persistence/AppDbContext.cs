using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Infrastructure.Persistence;

/// <summary>
/// Provider-agnostic model. Database-specific details (filtered indexes, included columns, migrations)
/// belong to the provider projects, e.g. LanguageApp.Infrastructure.SqlServer.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork {
	public DbSet<User> Users => Set<User>();
	public DbSet<UserSettings> UserSettings => Set<UserSettings>();
	public DbSet<Translation> Translations => Set<Translation>();
	public DbSet<TranslationLearningInfo> TranslationLearningInfos => Set<TranslationLearningInfo>();
	public DbSet<Pronunciation> Pronunciations => Set<Pronunciation>();

	protected override void OnModelCreating(ModelBuilder modelBuilder) {
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
	}
}
