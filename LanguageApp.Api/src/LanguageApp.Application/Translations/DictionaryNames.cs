namespace LanguageApp.Application.Translations;

internal static class DictionaryNames {
	/// <summary>The dictionary used for new users.</summary>
	public static string Default(IReadOnlyList<string> available) => available.FirstOrDefault() ?? "";

	/// <summary>The requested dictionary when it exists, otherwise the default one.</summary>
	public static string Resolve(IReadOnlyList<string> available, string requested) =>
		available.Contains(requested) ? requested : Default(available);
}
