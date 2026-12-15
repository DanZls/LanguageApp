using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageApp.Infrastructure.SqlServer;

/// <summary>SQL Server-only refinements of the provider-agnostic model.</summary>
internal sealed class SqlServerModelCustomizer(ModelCustomizerDependencies dependencies) : RelationalModelCustomizer(dependencies) {
	public override void Customize(ModelBuilder modelBuilder, DbContext context) {
		base.Customize(modelBuilder, context);

		// Date columns included to avoid key lookups
		modelBuilder.Entity<TranslationLearningInfo>()
			.HasIndex(info => new { info.UserEmail, info.TranslationId })
			.IncludeProperties(info => new { info.LastViewAt });
	}
}
