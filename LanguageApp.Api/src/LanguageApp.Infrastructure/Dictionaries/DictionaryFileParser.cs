using LanguageApp.Domain.Entities;

namespace LanguageApp.Infrastructure.Dictionaries;

internal static class DictionaryFileParser {
	public static List<Translation> ParseGeneratedDictionary(
		string dictionaryPath,
		uint startPageNumber = 0,
		uint endPageNumber = 0
	) {
		List<Translation> dictionaryList = [];
		for (uint pageNumber = startPageNumber; pageNumber <= endPageNumber; pageNumber++) {
			string path = $"{dictionaryPath}/{pageNumber}.txt";
			var dictionaryPageList = File.ReadAllLines(path)
				.Select(line => {
					string[] splitLine = line.Split('|');
					return new Translation {
						Id = int.Parse(splitLine[0]),
						Term = splitLine[1],
						TermMeaning = splitLine[2],
						TermTranslation = splitLine[3],
						TermTranslationTags = splitLine[4].ToLower().Replace(" ", "").Split("; "),
					};
				});
			dictionaryList.AddRange(dictionaryPageList);
		}
		return dictionaryList;
	}
}
