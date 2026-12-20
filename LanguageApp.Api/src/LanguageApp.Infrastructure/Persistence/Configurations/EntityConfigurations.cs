using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageApp.Infrastructure.Persistence.Configurations;

internal sealed class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings> {
	public void Configure(EntityTypeBuilder<UserSettings> builder) {
		builder.ToTable("UserSettings");
		builder.HasKey(s => s.UserEmail);
		builder.Property(s => s.UserEmail).HasMaxLength(256);
		builder.Property(s => s.DictionaryName).HasMaxLength(100);
		builder.Property(s => s.VocabularyBatchSize).HasDefaultValue(UserSettings.DefaultVocabularyBatchSize);
		builder.Property(s => s.SuccessfulAttemptsToLearn).HasDefaultValue(UserSettings.DefaultSuccessfulAttemptsToLearn);
		builder.Property(s => s.DaysAfterLastLearn).HasDefaultValue(UserSettings.DefaultDaysAfterLastLearn);
	}
}

internal sealed class TranslationLearningInfoConfiguration : IEntityTypeConfiguration<TranslationLearningInfo> {
	public void Configure(EntityTypeBuilder<TranslationLearningInfo> builder) {
		builder.ToTable("TranslationLearningInfoTable");
		builder.Property(info => info.UserEmail).HasMaxLength(256);
		builder.Property(info => info.DictionaryName).HasMaxLength(100);
		// One progress row per user and dictionary entry; also serves the "all progress of a user in a dictionary" lookup.
		// Providers may refine it (e.g. included columns on SQL Server).
		builder.HasIndex(info => new { info.UserEmail, info.DictionaryName, info.TranslationId }).IsUnique();
	}
}

internal sealed class DictionaryEntryConfiguration : IEntityTypeConfiguration<DictionaryEntry> {
	public void Configure(EntityTypeBuilder<DictionaryEntry> builder) {
		builder.ToTable("Dictionaries");
		builder.Property(entry => entry.DictionaryName).HasMaxLength(100);
		builder.Property(entry => entry.TranslationAlternatives).HasColumnType("text[]").HasDefaultValueSql("'{}'");
		builder.HasIndex(entry => new { entry.DictionaryName, entry.TranslationId }).IsUnique();
	}
}

internal sealed class PronunciationConfiguration : IEntityTypeConfiguration<Pronunciation> {
	public void Configure(EntityTypeBuilder<Pronunciation> builder) {
		builder.ToTable("Pronunciations");
		builder.Property(p => p.DictionaryName).HasMaxLength(100);
		// The audio column is named "Pronunciation" (a property can't share its type's name)
		builder.Property(p => p.Audio).HasColumnName("Pronunciation");
		builder.HasIndex(p => new { p.DictionaryName, p.TranslationId }).IsUnique();
	}
}

internal sealed class MarkedWordConfiguration : IEntityTypeConfiguration<MarkedWord> {
	public void Configure(EntityTypeBuilder<MarkedWord> builder) {
		builder.ToTable("Marked");
		builder.Property(w => w.UserEmail).HasMaxLength(256);
		builder.Property(w => w.DictionaryName).HasMaxLength(100);
		builder.HasIndex(w => new { w.UserEmail, w.DictionaryName, w.TranslationId }).IsUnique();
	}
}

internal sealed class SkippedWordConfiguration : IEntityTypeConfiguration<SkippedWord> {
	public void Configure(EntityTypeBuilder<SkippedWord> builder) {
		builder.ToTable("Skipped");
		builder.Property(w => w.UserEmail).HasMaxLength(256);
		builder.Property(w => w.DictionaryName).HasMaxLength(100);
		builder.HasIndex(w => new { w.UserEmail, w.DictionaryName, w.TranslationId }).IsUnique();
	}
}
