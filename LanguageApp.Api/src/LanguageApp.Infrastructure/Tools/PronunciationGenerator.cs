using LanguageApp.Application.Abstractions;
using LanguageApp.Application.Tools;
using LanguageApp.Infrastructure.Dictionaries;

namespace LanguageApp.Infrastructure.Tools;

internal sealed class PronunciationGenerator(ITextToSpeechService textToSpeech) : IPronunciationGenerator {
	public async Task GenerateGermanPronunciationsAsync(CancellationToken cancellationToken = default) {
		string languageTag = "de-DE";
		string voiceModelTag = "de-DE-ConradNeural"; // de-DE-KatjaNeural de-DE-ConradNeural de-DE-BerndNeural

		var translations = DictionaryFileParser.ParseGeneratedDictionary(ResourcePaths.RuDeDictionaryPages, 0, 199);

		foreach (var translation in translations) {
			if (translation.Id < 1001 || translation.Id > 5000)
				continue;
			byte[] audio = await textToSpeech.GetAudioAsync(
				translation.TermTranslation,
				languageTag,
				voiceModelTag,
				cancellationToken
			);
			await File.WriteAllBytesAsync(
				path: $"{ResourcePaths.GermanAudio}/{translation.Id}--{translation.TermTranslation}.mp3",
				bytes: audio,
				cancellationToken
			);
		}
	}
}
