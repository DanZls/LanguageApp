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
