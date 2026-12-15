using LanguageApp.Application.Abstractions;

namespace LanguageApp.Application.Translations;

internal static class DictionaryNames {
	/// <summary>The dictionary used for new users.</summary>
	public static string Default(IDictionaryCatalog dictionaries) =>
		dictionaries.DictionaryNames.FirstOrDefault() ?? "";

	/// <summary>The requested dictionary when it exists, otherwise the default one.</summary>
	public static string Resolve(IDictionaryCatalog dictionaries, string requested) =>
		dictionaries.DictionaryNames.Contains(requested) ? requested : Default(dictionaries);
}
