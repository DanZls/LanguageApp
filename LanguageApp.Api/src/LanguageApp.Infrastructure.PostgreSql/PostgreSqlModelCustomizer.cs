using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LanguageApp.Infrastructure.PostgreSql;

/// <summary>PostgreSQL-only refinements of the provider-agnostic model.</summary>
internal sealed class PostgreSqlModelCustomizer(ModelCustomizerDependencies dependencies) : RelationalModelCustomizer(dependencies) {
	public override void Customize(ModelBuilder modelBuilder, DbContext context) {
		base.Customize(modelBuilder, context);

		// "timestamp with time zone" only accepts UTC offsets in Npgsql, while the app works with local offsets.
		// The instant is kept; only the offset is normalised.
		ValueConverter<DateTimeOffset, DateTimeOffset> toUtc = new(v => v.ToUniversalTime(), v => v);
		ValueConverter<DateTimeOffset?, DateTimeOffset?> toUtcNullable = new(v => v.HasValue ? v.Value.ToUniversalTime() : v, v => v);
		foreach (IMutableEntityType entity in modelBuilder.Model.GetEntityTypes()) {
			foreach (IMutableProperty property in entity.GetProperties()) {
				if (property.ClrType == typeof(DateTimeOffset))
					property.SetValueConverter(toUtc);
				else if (property.ClrType == typeof(DateTimeOffset?))
					property.SetValueConverter(toUtcNullable);
			}
		}
	}
}
