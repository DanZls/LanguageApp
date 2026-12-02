namespace LanguageApp.Infrastructure.Tools;

// Resource folders are resolved against the working directory (the API project folder).
internal static class ResourcePaths {
	public const string RuDeDictionaryPages = "Resources/Processed/DictionaryRuDeFrequencyPages";
	public const string GermanAudio = "Resources/Audio/German";
	public const string OzhegovPagesTemplate = "Resources/Processed/DictExplRuOzhegovPages/DictExplRuOzhegov{pageNumber}.txt";
	public const string OzhegovCombined = "Resources/Processed/DictExplRuOzhegovProcessed.txt";
}
