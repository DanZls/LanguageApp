using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Infrastructure.Persistence;

/// <summary>
/// Provider-agnostic model. Database-specific details (filtered indexes, included columns, migrations)
/// belong to the provider projects, e.g. LanguageApp.Infrastructure.PostgreSql.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork {
	public DbSet<UserSettings> UserSettings => Set<UserSettings>();
	public DbSet<DictionaryEntry> Dictionaries => Set<DictionaryEntry>();
	public DbSet<Pronunciation> Pronunciations => Set<Pronunciation>();
	public DbSet<MarkedWord> Marked => Set<MarkedWord>();
	public DbSet<SkippedWord> Skipped => Set<SkippedWord>();
	public DbSet<TranslationLearningInfo> TranslationLearningInfos => Set<TranslationLearningInfo>();

	protected override void OnModelCreating(ModelBuilder modelBuilder) {
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
	}
}
