using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageApp.Infrastructure.SqlServer;

/// <summary>SQL Server-only refinements of the provider-agnostic model.</summary>
internal sealed class SqlServerModelCustomizer(ModelCustomizerDependencies dependencies) : RelationalModelCustomizer(dependencies) {
	public override void Customize(ModelBuilder modelBuilder, DbContext context) {
		base.Customize(modelBuilder, context);

		// Progress columns included so loading a user's progress never needs key lookups
		modelBuilder.Entity<TranslationLearningInfo>()
			.HasIndex(info => new { info.UserEmail, info.DictionaryName, info.TranslationId })
			.IncludeProperties(info => new { info.LearnMeter, info.LastViewAt, info.LastLearnAt });
	}
}
