using LanguageApp.Application.Abstractions;
using LanguageApp.Application.Tools;
using LanguageApp.Domain.Entities;
using LanguageApp.Infrastructure.Dictionaries;

namespace LanguageApp.Infrastructure.Tools;

internal sealed class DictionaryImporter(IUnitOfWork unitOfWork) : IDictionaryImporter {
	public async Task ImportRuDeTranslationsAsync(CancellationToken cancellationToken = default) {
		var translations = DictionaryFileParser.ParseGeneratedDictionary(ResourcePaths.RuDeDictionaryPages, 1, 99);
		foreach (Translation translation in translations) {
			byte[] audioBytes = await File.ReadAllBytesAsync(
				$"{ResourcePaths.GermanAudio}/{translation.Id}--{translation.TermTranslation}.mp3", cancellationToken);
			translation.Pronunciation = new Pronunciation {
				Term = translation.TermTranslation,
				LanguageTag = translation.Language2Tag ?? "",
				Audio = audioBytes,
			};
			// TODO: the translations are parsed but never added to the context (the original code had this
			// call commented out), so SaveChanges below currently persists nothing.
		}
		await unitOfWork.SaveChangesAsync(cancellationToken);
	}
}
