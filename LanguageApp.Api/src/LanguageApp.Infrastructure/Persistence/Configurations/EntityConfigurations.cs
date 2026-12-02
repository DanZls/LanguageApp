using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageApp.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User> {
	public void Configure(EntityTypeBuilder<User> builder) {
		builder.ToTable("Users");
		builder.HasIndex(user => user.Email).IsUnique();
	}
}

internal sealed class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings> {
	public void Configure(EntityTypeBuilder<UserSettings> builder) {
		builder.ToTable("UserSettings");
		builder.HasKey(s => s.UserId);
		builder.HasOne(s => s.User)
			.WithOne(user => user.Settings)
			.HasForeignKey<UserSettings>(s => s.UserId)
			.OnDelete(DeleteBehavior.Cascade);
		builder.Property(s => s.Language1Tag).HasMaxLength(10);
		builder.Property(s => s.Language2Tag).HasMaxLength(10);
		builder.Property(s => s.VocabularyBatchSize).HasDefaultValue(UserSettings.DefaultVocabularyBatchSize);
		builder.Property(s => s.SuccessfulAttemptsToLearn).HasDefaultValue(UserSettings.DefaultSuccessfulAttemptsToLearn);
		builder.Property(s => s.DaysAfterLastLearn).HasDefaultValue(UserSettings.DefaultDaysAfterLastLearn);
	}
}

internal sealed class TranslationConfiguration : IEntityTypeConfiguration<Translation> {
	public void Configure(EntityTypeBuilder<Translation> builder) {
		builder.ToTable("Translations");
		// Language pair filter + FrequencyIndex ordering. Providers may refine it (e.g. a filtered index
		// restricted to non-skipped rows on SQL Server).
		builder.HasIndex(translation => new { translation.Language1Tag, translation.Language2Tag, translation.FrequencyIndex });
	}
}

internal sealed class TranslationLearningInfoConfiguration : IEntityTypeConfiguration<TranslationLearningInfo> {
	public void Configure(EntityTypeBuilder<TranslationLearningInfo> builder) {
		builder.ToTable("TranslationLearningInfoTable");
		// User lookup + join to Translation. Providers may refine it (e.g. included date columns on SQL Server).
		builder.HasIndex(info => new { info.UserId, info.TranslationId });
	}
}

internal sealed class PronunciationConfiguration : IEntityTypeConfiguration<Pronunciation> {
	public void Configure(EntityTypeBuilder<Pronunciation> builder) {
		builder.ToTable("Pronunciations");
		// 1:1 with Translation; the audio column is named "Pronunciation" (a property can't share its type's name)
		builder.HasOne(p => p.Translation)
			.WithOne(translation => translation.Pronunciation)
			.HasForeignKey<Pronunciation>(p => p.TranslationId)
			.OnDelete(DeleteBehavior.Cascade);
		builder.HasIndex(p => p.TranslationId).IsUnique();
		builder.Property(p => p.LanguageTag).HasMaxLength(10);
		builder.Property(p => p.Audio).HasColumnName("Pronunciation");
	}
}
