namespace LanguageApp.Application.Abstractions;

public interface ITextToSpeechService {
	/// <returns>MP3 audio.</returns>
	Task<byte[]> GetAudioAsync(string text, string languageTag, string voiceModelTag, CancellationToken cancellationToken = default);
}
