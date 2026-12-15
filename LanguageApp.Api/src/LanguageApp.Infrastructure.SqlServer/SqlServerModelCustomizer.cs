using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageApp.Infrastructure.SqlServer;

/// <summary>SQL Server-only refinements of the provider-agnostic model.</summary>
internal sealed class SqlServerModelCustomizer(ModelCustomizerDependencies dependencies) : RelationalModelCustomizer(dependencies) {
	public override void Customize(ModelBuilder modelBuilder, DbContext context) {
		base.Customize(modelBuilder, context);

		// Restricted to non-skipped rows
		modelBuilder.Entity<Translation>()
			.HasIndex(translation => new { translation.Language1Tag, translation.Language2Tag, translation.FrequencyIndex })
			.HasFilter("[IsSkipped] = 0");

		// Date columns included to avoid key lookups
		modelBuilder.Entity<TranslationLearningInfo>()
			.HasIndex(info => new { info.UserEmail, info.TranslationId })
			.IncludeProperties(info => new { info.FirstLearnAt, info.SecondLearnAt, info.ThirdLearnAt, info.LastViewAt });
	}
}
