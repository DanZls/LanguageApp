namespace LanguageApp.Infrastructure.Speech;

public sealed class AzureSpeechOptions {
	public const string SectionName = "AzureSpeech";

	public string ApiKey { get; set; } = "";
	public string Region { get; set; } = "";
}
