using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LanguageApp.Infrastructure.Persistence.Repositories;

internal sealed class TranslationRepository(AppDbContext db) : ITranslationRepository {
	public Task<List<int>> GetIdsByLanguagePairAsync(string language1Tag, string language2Tag, CancellationToken cancellationToken = default) =>
		db.Translations
			.AsNoTracking()
			.Where(translation => translation.Language1Tag == language1Tag && translation.Language2Tag == language2Tag)
			.Select(translation => translation.Id)
			.ToListAsync(cancellationToken);

	public void SetFlags(int translationId, bool? isFlagged, bool? isSkipped) {
		if (isFlagged == null && isSkipped == null)
			return;

		// Stub entity so only the changed flag columns are written and the audio blob is never loaded
		Translation stub = new() { Id = translationId };
		db.Translations.Attach(stub);

		if (isFlagged != null) {
			stub.IsFlagged = isFlagged.Value;
			db.Entry(stub).Property(t => t.IsFlagged).IsModified = true;
		}
		if (isSkipped != null) {
			stub.IsSkipped = isSkipped.Value;
			db.Entry(stub).Property(t => t.IsSkipped).IsModified = true;
		}
	}
}
